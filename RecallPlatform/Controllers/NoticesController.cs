using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RecallPlatform.Data;
using RecallPlatform.Models;

namespace RecallPlatform.Controllers;

[Authorize(Roles = "Employee")]
public class NoticesController : Controller
{
    private const int MaxResults = 100;
    private readonly ApplicationDbContext _db;

    public NoticesController(ApplicationDbContext db) => _db = db;

    public async Task<IActionResult> Index(string? q, string? classification, string? status, int? reviewId)
    {
        var query = _db.RecallNotices.AsNoTracking().AsQueryable();

        var words = string.IsNullOrWhiteSpace(q)
            ? Array.Empty<string>()
            : q.Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

        // Every word must match at least one searchable field (AND across words).
        foreach (var word in words)
        {
            var like = $"%{word}%";
            query = query.Where(n =>
                EF.Functions.Like(n.RecallNumber, like) ||
                EF.Functions.Like(n.ProductDescription, like) ||
                EF.Functions.Like(n.ReasonForRecall, like) ||
                EF.Functions.Like(n.RecallingFirm, like) ||
                EF.Functions.Like(n.ProductCode, like) ||
                EF.Functions.Like(n.ProductCodeName, like) ||
                EF.Functions.Like(n.TradeName, like));
        }

        if (!string.IsNullOrWhiteSpace(classification))
            query = query.Where(n => n.Classification == classification);

        if (status == "Ongoing")
            query = query.Where(n => n.TerminationDate == null);
        else if (status == "Terminated")
            query = query.Where(n => n.TerminationDate != null);

        List<RecallNotice> results;
        int total;
        if (words.Length > 0)
        {
            // Smarter search: rank by where the words matched, best match first.
            var matched = await query.ToListAsync();
            total = matched.Count;
            results = matched
                .OrderByDescending(n => Score(n, words))
                .ThenByDescending(n => n.ClassificationDate)
                .ThenBy(n => n.RecallNumber)
                .Take(MaxResults)
                .ToList();
        }
        else
        {
            total = await query.CountAsync();
            results = await query
                .OrderByDescending(n => n.ClassificationDate)
                .ThenBy(n => n.RecallNumber)
                .Take(MaxResults)
                .ToListAsync();
        }

        string? reviewTitle = null;
        var added = new HashSet<int>();
        if (reviewId.HasValue)
        {
            reviewTitle = await _db.RiskReviews
                .Where(r => r.Id == reviewId.Value)
                .Select(r => r.Title)
                .FirstOrDefaultAsync();
            if (reviewTitle == null)
            {
                reviewId = null;
            }
            else
            {
                added = (await _db.ReviewNotices
                    .Where(rn => rn.RiskReviewId == reviewId.Value)
                    .Select(rn => rn.RecallNoticeId)
                    .ToListAsync()).ToHashSet();
            }
        }

        var model = new NoticeSearchViewModel
        {
            Query = q,
            Classification = classification,
            Status = status,
            ReviewId = reviewId,
            ReviewTitle = reviewTitle,
            AddedNoticeIds = added,
            RankedByMatch = words.Length > 0,
            Statuses = new List<string> { "Ongoing", "Terminated" },
            Classifications = await _db.RecallNotices
                .Where(n => n.Classification != null)
                .Select(n => n.Classification!)
                .Distinct()
                .OrderBy(c => c)
                .ToListAsync(),
            TotalCount = total,
            Results = results
        };

        return View(model);
    }

    // Weights: recall number and trade name are the strongest signals, reason is the weakest.
    private static int Score(RecallNotice n, string[] words)
    {
        var score = 0;
        foreach (var w in words)
        {
            score += Hit(n.RecallNumber, w) * 5
                   + Hit(n.TradeName, w) * 4
                   + Hit(n.ProductCodeName, w) * 3
                   + Hit(n.ProductDescription, w) * 3
                   + Hit(n.ProductCode, w) * 2
                   + Hit(n.RecallingFirm, w) * 2
                   + Hit(n.ReasonForRecall, w);
        }
        return score;
    }

    private static int Hit(string? field, string word) =>
        field != null && field.Contains(word, StringComparison.OrdinalIgnoreCase) ? 1 : 0;
}
