using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace RecallPlatform.Models;

public class Comment
{
    public int Id { get; set; }

    public int RiskReviewId { get; set; }
    public RiskReview? RiskReview { get; set; }

    public int? ReviewNoticeId { get; set; }
    public ReviewNotice? ReviewNotice { get; set; }

    [Required]
    public string AuthorUserId { get; set; } = string.Empty;
    public IdentityUser? Author { get; set; }

    [Required, StringLength(20)]
    public string AuthorRole { get; set; } = string.Empty;

    [Required, StringLength(1000)]
    public string Body { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
