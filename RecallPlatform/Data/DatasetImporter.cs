using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using RecallPlatform.Models;

namespace RecallPlatform.Data;

public static class DatasetImporter
{
    public static async Task ImportAsync(ApplicationDbContext db, string contentRoot, ILogger logger)
    {
        // Remove the old demo notices from earlier steps.
        await db.RecallNotices
            .Where(n => n.RecallNumber.StartsWith("SAMPLE-"))
            .ExecuteDeleteAsync();

        if (await db.RecallNotices.AnyAsync()) return;

        var path = Path.Combine(contentRoot, "Data", "recall-notices.json");
        if (!File.Exists(path))
        {
            logger.LogWarning("Dataset file not found at {Path}", path);
            return;
        }

        await using var stream = File.OpenRead(path);
        var notices = await JsonSerializer.DeserializeAsync<List<RecallNotice>>(
            stream, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

        if (notices is null || notices.Count == 0) return;

        db.RecallNotices.AddRange(notices);
        await db.SaveChangesAsync();
        logger.LogInformation("Imported {Count} recall notices", notices.Count);
    }
}
