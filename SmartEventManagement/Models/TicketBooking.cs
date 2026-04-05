using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SmartEventManagement.Models;

public class TicketBooking
{
    public int Id { get; set; }
    public int EventId { get; set; }
    public CommunityEvent? Event { get; set; }
    public int MemberId { get; set; }
    public Member? Member { get; set; }

    [Required]
    [MaxLength(160)]
    public string EventName { get; set; } = string.Empty;

    public SeatType SeatType { get; set; }
    public int Quantity { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal UnitPrice { get; set; }

    public DateTime BookedOn { get; set; } = DateTime.UtcNow;

    [NotMapped]
    public decimal TotalPrice => UnitPrice * Quantity;
}
