using System.ComponentModel.DataAnnotations;

namespace SmartEventManagement.Models.ViewModels;

public class SubmitReviewViewModel
{
    public int EventId { get; set; }
    public string EventName { get; set; } = string.Empty;

    [Range(1, 5)]
    public int Rating { get; set; } = 5;

    [Required]
    [StringLength(500)]
    public string Comment { get; set; } = string.Empty;
}
