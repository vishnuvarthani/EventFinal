using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SmartEventManagement.Models;

public class CommunityEvent
{
    public int Id { get; set; }

    [Required]
    [MaxLength(160)]
    public string Name { get; set; } = string.Empty;

    public EventCategory Category { get; set; }
    public DateTime EventDate { get; set; }

    [Required]
    [MaxLength(160)]
    public string Venue { get; set; } = string.Empty;

    [Required]
    [MaxLength(1000)]
    public string Description { get; set; } = string.Empty;

    [Required]
    [MaxLength(120)]
    public string Organizer { get; set; } = string.Empty;

    [MaxLength(400)]
    public string ImageUrl { get; set; } = string.Empty;

    public List<EventSeatOption> SeatOptions { get; set; } = [];
    public List<EventReview> Reviews { get; set; } = [];
    public List<TicketBooking> Bookings { get; set; } = [];

    [NotMapped]
    public decimal StartingPrice => SeatOptions.Count == 0 ? 0 : SeatOptions.Min(s => s.Price);

    [NotMapped]
    public bool IsAvailable => SeatOptions.Any(s => s.Remaining > 0);
}
