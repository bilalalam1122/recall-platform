using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace RecallPlatform.Models;

public class RiskReview
{
    public int Id { get; set; }

    [Required, StringLength(150)]
    public string Title { get; set; } = string.Empty;

    [Required, StringLength(2000)]
    public string Description { get; set; } = string.Empty;

    [Required]
    public string CreatedByUserId { get; set; } = string.Empty;
    public IdentityUser? CreatedBy { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<ReviewNotice> ReviewNotices { get; set; } = new List<ReviewNotice>();
    public ICollection<ReviewShare> Shares { get; set; } = new List<ReviewShare>();
    public ICollection<Comment> Comments { get; set; } = new List<Comment>();
}