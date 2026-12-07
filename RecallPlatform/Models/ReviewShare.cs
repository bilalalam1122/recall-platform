using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace RecallPlatform.Models;

public class ReviewShare
{
    public int Id { get; set; }

    public int RiskReviewId { get; set; }
    public RiskReview? RiskReview { get; set; }

    [Required]
    public string CustomerUserId { get; set; } = string.Empty;
    public IdentityUser? Customer { get; set; }

    [Required]
    public string SharedByUserId { get; set; } = string.Empty;
    public IdentityUser? SharedBy { get; set; }

    public DateTime SharedAt { get; set; } = DateTime.UtcNow;
}
