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

    public async Task<IActionResult> Index(string? q, string? classification, string? status)
    {
        var query = _db.RecallNotices.AsNoTracking().AsQueryable();

        // Every word must match at least one searchable field (AND across words).
        if (!string.IsNullOrWhiteSpace(q))
        {
            var words = q.Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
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
        }

        if (!string.IsNullOrWhiteSpace(classification))
            query = query.Where(n => n.Classification == classification);

        if (status == "Ongoing")
            query = query.Where(n => n.TerminationDate == null);
        else if (status == "Terminated")
            query = query.Where(n => n.TerminationDate != null);

        var model = new NoticeSearchViewModel
        {
            Query = q,
            Classification = classification,
            Status = status,
            Statuses = new List<string> { "Ongoing", "Terminated" },
            Classifications = await _db.RecallNotices
                .Where(n => n.Classification != null)
                .Select(n => n.Classification!)
                .Distinct()
                .OrderBy(c => c)
                .ToListAsync(),
            TotalCount = await query.CountAsync(),
            Results = await query
                .OrderByDescending(n => n.ClassificationDate)
                .ThenBy(n => n.RecallNumber)
                .Take(MaxResults)
                .ToListAsync()
        };

        return View(model);
    }
}
