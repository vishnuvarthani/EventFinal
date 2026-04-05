using System.ComponentModel.DataAnnotations;

namespace SmartEventManagement.Models;

public class EventReview
{
    public int Id { get; set; }
    public int EventId { get; set; }
    public CommunityEvent? Event { get; set; }
    public int MemberId { get; set; }
    public Member? Member { get; set; }

    [Required]
    [MaxLength(120)]
    public string MemberName { get; set; } = string.Empty;

    public int Rating { get; set; }

    [Required]
    [MaxLength(500)]
    public string Comment { get; set; } = string.Empty;

    public DateTime SubmittedOn { get; set; } = DateTime.UtcNow;
}
