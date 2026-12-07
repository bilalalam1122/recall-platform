using System.ComponentModel.DataAnnotations;

namespace RecallPlatform.Models;

public class RecallNotice
{
    public int Id { get; set; }

    [Required, StringLength(50)]
    public string RecallNumber { get; set; } = string.Empty;

    [Required]
    public string ProductDescription { get; set; } = string.Empty;

    public string? ReasonForRecall { get; set; }

    [StringLength(200)]
    public string? RecallingFirm { get; set; }

    [StringLength(20)]
    public string? Classification { get; set; }

    [StringLength(50)]
    public string? Status { get; set; }

    public DateTime? DateInitiated { get; set; }

    [StringLength(20)]
    public string? ProductCode { get; set; }

    public ICollection<ReviewNotice> ReviewNotices { get; set; } = new List<ReviewNotice>();
}
