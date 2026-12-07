using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RecallPlatform.Data;
using RecallPlatform.Models;

namespace RecallPlatform.Controllers;

[Authorize(Roles = "Employee")]
public class ReviewsController : Controller
{
    private readonly ApplicationDbContext _db;
    private readonly UserManager<IdentityUser> _userManager;

    public ReviewsController(ApplicationDbContext db, UserManager<IdentityUser> userManager)
    {
        _db = db;
        _userManager = userManager;
    }

    private string CurrentUserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    // ---------- Reviews ----------

    public async Task<IActionResult> Index()
    {
        var reviews = await _db.RiskReviews
            .AsNoTracking()
            .Include(r => r.CreatedBy)
            .Include(r => r.ReviewNotices)
            .Include(r => r.Shares)
            .Include(r => r.Comments)
            .AsSplitQuery()
            .OrderByDescending(r => r.CreatedAt)
            .ToListAsync();
        return View(reviews);
    }

    private async Task<RiskReview?> LoadFullReviewAsync(int id) =>
        await _db.RiskReviews
            .AsNoTracking()
            .Include(r => r.CreatedBy)
            .Include(r => r.ReviewNotices).ThenInclude(rn => rn.RecallNotice)
            .Include(r => r.Shares).ThenInclude(s => s.Customer)
            .Include(r => r.Comments).ThenInclude(c => c.Author)
            .Include(r => r.Comments).ThenInclude(c => c.ReviewNotice).ThenInclude(rn => rn!.RecallNotice)
            .AsSplitQuery()
            .FirstOrDefaultAsync(r => r.Id == id);

    public async Task<IActionResult> Details(int id)
    {
        var review = await LoadFullReviewAsync(id);
        if (review == null) return NotFound();

        // Customers who could still be given access: everyone who is not an employee
        // and does not already have this review shared with them.
        var employeeIds = (await _userManager.GetUsersInRoleAsync("Employee")).Select(u => u.Id).ToHashSet();
        var alreadyShared = review.Shares.Select(s => s.CustomerUserId).ToHashSet();
        ViewBag.AvailableCustomers = await _userManager.Users
            .Where(u => !employeeIds.Contains(u.Id) && !alreadyShared.Contains(u.Id))
            .OrderBy(u => u.UserName)
            .ToListAsync();

        return View(review);
    }

    public async Task<IActionResult> Report(int id)
    {
        var review = await LoadFullReviewAsync(id);
        if (review == null) return NotFound();
        return View(review);
    }

    public IActionResult Create() => View(new RiskReview());

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Title,Description")] RiskReview review)
    {
        review.CreatedByUserId = CurrentUserId;
        review.CreatedAt = DateTime.UtcNow;

        // The owner is set here on the server, never taken from the form.
        ModelState.Clear();
        if (!TryValidateModel(review)) return View(review);

        _db.RiskReviews.Add(review);
        await _db.SaveChangesAsync();
        TempData["Success"] = "Review created.";
        return RedirectToAction(nameof(Details), new { id = review.Id });
    }

    public async Task<IActionResult> Edit(int id)
    {
        var review = await _db.RiskReviews.FindAsync(id);
        if (review == null) return NotFound();
        return View(review);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Title,Description")] RiskReview input)
    {
        var review = await _db.RiskReviews.FindAsync(id);
        if (review == null) return NotFound();

        review.Title = input.Title;
        review.Description = input.Description;

        ModelState.Clear();
        if (!TryValidateModel(review)) return View(review);

        await _db.SaveChangesAsync();
        TempData["Success"] = "Review updated.";
        return RedirectToAction(nameof(Details), new { id });
    }

    public async Task<IActionResult> Delete(int id)
    {
        var review = await _db.RiskReviews
            .AsNoTracking()
            .Include(r => r.ReviewNotices)
            .Include(r => r.Shares)
            .Include(r => r.Comments)
            .AsSplitQuery()
            .FirstOrDefaultAsync(r => r.Id == id);
        if (review == null) return NotFound();
        return View(review);
    }

    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var review = await _db.RiskReviews.FindAsync(id);
        if (review != null)
        {
            _db.RiskReviews.Remove(review);   // notices, shares and comments cascade
            await _db.SaveChangesAsync();
            TempData["Success"] = "Review deleted.";
        }
        return RedirectToAction(nameof(Index));
    }

    // ---------- Notices inside a review ----------

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> AddNotice(int reviewId, int noticeId, string? returnUrl)
    {
        var reviewExists = await _db.RiskReviews.AnyAsync(r => r.Id == reviewId);
        var noticeExists = await _db.RecallNotices.AnyAsync(n => n.Id == noticeId);
        if (!reviewExists || !noticeExists) return NotFound();

        var already = await _db.ReviewNotices
            .AnyAsync(rn => rn.RiskReviewId == reviewId && rn.RecallNoticeId == noticeId);

        if (already)
        {
            TempData["Info"] = "That notice is already in the review.";
        }
        else
        {
            _db.ReviewNotices.Add(new ReviewNotice { RiskReviewId = reviewId, RecallNoticeId = noticeId });
            await _db.SaveChangesAsync();
            TempData["Success"] = "Notice added to the review.";
        }

        if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
            return LocalRedirect(returnUrl);
        return RedirectToAction(nameof(Details), new { id = reviewId });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateNotice(int id, string relevance, string? employeeNote)
    {
        var rn = await _db.ReviewNotices.FindAsync(id);
        if (rn == null) return NotFound();

        var allowed = new[] { "High", "Medium", "Low" };
        if (!allowed.Contains(relevance))
        {
            TempData["Error"] = "Relevance must be High, Medium or Low.";
            return RedirectToAction(nameof(Details), new { id = rn.RiskReviewId });
        }
        if (employeeNote != null && employeeNote.Length > 1000)
        {
            TempData["Error"] = "The note can be at most 1000 characters.";
            return RedirectToAction(nameof(Details), new { id = rn.RiskReviewId });
        }

        rn.Relevance = relevance;
        rn.EmployeeNote = string.IsNullOrWhiteSpace(employeeNote) ? null : employeeNote.Trim();
        await _db.SaveChangesAsync();
        TempData["Success"] = "Notice updated.";
        return RedirectToAction(nameof(Details), new { id = rn.RiskReviewId });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> RemoveNotice(int id)
    {
        var rn = await _db.ReviewNotices.FindAsync(id);
        if (rn == null) return NotFound();

        var reviewId = rn.RiskReviewId;
        _db.ReviewNotices.Remove(rn);
        await _db.SaveChangesAsync();
        TempData["Success"] = "Notice removed from the review.";
        return RedirectToAction(nameof(Details), new { id = reviewId });
    }

    // ---------- Comments ----------

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> AddComment(int reviewId, int? reviewNoticeId, string? body)
    {
        body = body?.Trim() ?? string.Empty;
        if (body.Length == 0 || body.Length > 1000)
        {
            TempData["Error"] = "A comment must be between 1 and 1000 characters.";
            return RedirectToAction(nameof(Details), new { id = reviewId });
        }

        if (!await _db.RiskReviews.AnyAsync(r => r.Id == reviewId)) return NotFound();

        if (reviewNoticeId.HasValue &&
            !await _db.ReviewNotices.AnyAsync(rn => rn.Id == reviewNoticeId && rn.RiskReviewId == reviewId))
        {
            TempData["Error"] = "That notice is not part of this review.";
            return RedirectToAction(nameof(Details), new { id = reviewId });
        }

        _db.Comments.Add(new Comment
        {
            RiskReviewId = reviewId,
            ReviewNoticeId = reviewNoticeId,
            AuthorUserId = CurrentUserId,
            AuthorRole = "Employee",
            Body = body
        });
        await _db.SaveChangesAsync();
        TempData["Success"] = "Comment added.";
        return RedirectToAction(nameof(Details), new { id = reviewId });
    }

    // ---------- Sharing ----------

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Share(int reviewId, string? customerUserId)
    {
        if (!await _db.RiskReviews.AnyAsync(r => r.Id == reviewId)) return NotFound();

        var customer = string.IsNullOrEmpty(customerUserId) ? null : await _userManager.FindByIdAsync(customerUserId);
        if (customer == null || await _userManager.IsInRoleAsync(customer, "Employee"))
        {
            TempData["Error"] = "Choose a valid customer to share with.";
            return RedirectToAction(nameof(Details), new { id = reviewId });
        }

        if (await _db.ReviewShares.AnyAsync(s => s.RiskReviewId == reviewId && s.CustomerUserId == customer.Id))
        {
            TempData["Info"] = "Already shared with that customer.";
            return RedirectToAction(nameof(Details), new { id = reviewId });
        }

        _db.ReviewShares.Add(new ReviewShare
        {
            RiskReviewId = reviewId,
            CustomerUserId = customer.Id,
            SharedByUserId = CurrentUserId
        });
        await _db.SaveChangesAsync();
        TempData["Success"] = $"Shared with {customer.UserName}.";
        return RedirectToAction(nameof(Details), new { id = reviewId });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Unshare(int id)
    {
        var share = await _db.ReviewShares.FindAsync(id);
        if (share == null) return NotFound();

        var reviewId = share.RiskReviewId;
        _db.ReviewShares.Remove(share);
        await _db.SaveChangesAsync();
        TempData["Success"] = "Access removed.";
        return RedirectToAction(nameof(Details), new { id = reviewId });
    }
}
