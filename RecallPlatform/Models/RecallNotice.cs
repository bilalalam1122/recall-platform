using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RecallPlatform.Models;

public class RecallNotice
{
    public int Id { get; set; }

    [Required, StringLength(50)]
    public string RecallNumber { get; set; } = string.Empty;

    [Required, StringLength(20)]
    public string ProductCode { get; set; } = string.Empty;

    [StringLength(200)]
    public string? ProductCodeName { get; set; }

    [StringLength(20)]
    public string? RegulationNumber { get; set; }

    [Required]
    public string ProductDescription { get; set; } = string.Empty;

    [StringLength(200)]
    public string? TradeName { get; set; }

    [StringLength(20)]
    public string? Classification { get; set; }

    public DateTime? ClassificationDate { get; set; }
    public DateTime? PostedDate { get; set; }
    public DateTime? TerminationDate { get; set; }

    public long? FeiNumber { get; set; }

    [StringLength(200)]
    public string? RecallingFirm { get; set; }

    public string? ReasonForRecall { get; set; }

    // Derived, not stored: a recall with no termination date is still ongoing.
    [NotMapped]
    public string Status => TerminationDate == null ? "Ongoing" : "Terminated";

    public ICollection<ReviewNotice> ReviewNotices { get; set; } = new List<ReviewNotice>();
}
