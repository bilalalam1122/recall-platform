using System.ComponentModel.DataAnnotations;

namespace RecallPlatform.Models;

public class ReviewNotice
{
    public int Id { get; set; }

    public int RiskReviewId { get; set; }
    public RiskReview? RiskReview { get; set; }

    public int RecallNoticeId { get; set; }
    public RecallNotice? RecallNotice { get; set; }

    [StringLength(20)]
    public string Relevance { get; set; } = "Medium";

    [StringLength(1000)]
    public string? EmployeeNote { get; set; }

    public DateTime AddedAt { get; set; } = DateTime.UtcNow;

    public ICollection<Comment> Comments { get; set; } = new List<Comment>();
}
