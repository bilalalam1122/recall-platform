using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RecallPlatform.Data;
using RecallPlatform.Models;

namespace RecallPlatform.Controllers;

// Any signed-in user can open this area, but they only ever see reviews that have
// a ReviewShare row for them. Employees are sent to the employee area instead.
[Authorize]
public class MyReviewsController : Controller
{
    private readonly ApplicationDbContext _db;

    public MyReviewsController(ApplicationDbContext db) => _db = db;

    private string CurrentUserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    public async Task<IActionResult> Index()
    {
        if (User.IsInRole("Employee")) return RedirectToAction("Index", "Reviews");

        var uid = CurrentUserId;
        var shares = await _db.ReviewShares
            .AsNoTracking()
            .Where(s => s.CustomerUserId == uid)
            .Include(s => s.RiskReview).ThenInclude(r => r!.ReviewNotices)
            .OrderByDescending(s => s.SharedAt)
            .ToListAsync();
        return View(shares);
    }

    public async Task<IActionResult> Details(int id)
    {
        if (User.IsInRole("Employee")) return RedirectToAction("Details", "Reviews", new { id });

        var uid = CurrentUserId;

        // No share row means no access. NotFound (not Forbid) so the page does not
        // even confirm that a review with this id exists.
        if (!await _db.ReviewShares.AnyAsync(s => s.RiskReviewId == id && s.CustomerUserId == uid))
            return NotFound();

        var review = await _db.RiskReviews
            .AsNoTracking()
            .Include(r => r.CreatedBy)
            .Include(r => r.ReviewNotices).ThenInclude(rn => rn.RecallNotice)
            // A customer sees employee comments and their own, never another customer's.
            .Include(r => r.Comments.Where(c => c.AuthorRole == "Employee" || c.AuthorUserId == uid))
                .ThenInclude(c => c.Author)
            .AsSplitQuery()
            .FirstOrDefaultAsync(r => r.Id == id);

        if (review == null) return NotFound();
        return View(review);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> AddComment(int reviewId, int? reviewNoticeId, string? body)
    {
        if (User.IsInRole("Employee")) return Forbid();

        var uid = CurrentUserId;
        if (!await _db.ReviewShares.AnyAsync(s => s.RiskReviewId == reviewId && s.CustomerUserId == uid))
            return NotFound();

        body = body?.Trim() ?? string.Empty;
        if (body.Length == 0 || body.Length > 1000)
        {
            TempData["Error"] = "A comment must be between 1 and 1000 characters.";
            return RedirectToAction(nameof(Details), new { id = reviewId });
        }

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
            AuthorUserId = uid,
            AuthorRole = "Customer",
            Body = body
        });
        await _db.SaveChangesAsync();
        TempData["Success"] = "Comment added.";
        return RedirectToAction(nameof(Details), new { id = reviewId });
    }
}
