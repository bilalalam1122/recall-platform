namespace RecallPlatform.Models;

public class NoticeSearchViewModel
{
    public string? Query { get; set; }
    public string? Classification { get; set; }
    public string? Status { get; set; }

    public List<string> Classifications { get; set; } = new();
    public List<string> Statuses { get; set; } = new();

    public List<RecallNotice> Results { get; set; } = new();
    public int TotalCount { get; set; }
}
