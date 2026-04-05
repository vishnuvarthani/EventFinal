using System.ComponentModel.DataAnnotations;

namespace SmartEventManagement.Models.ViewModels;

public class BookTicketViewModel
{
    public int EventId { get; set; }
    public string EventName { get; set; } = string.Empty;
    public DateTime EventDate { get; set; }
    public string Venue { get; set; } = string.Empty;
    public List<EventSeatOption> SeatOptions { get; set; } = [];

    [Required]
    [Display(Name = "Seat type")]
    public SeatType SeatType { get; set; }

    [Range(1, 10)]
    public int Quantity { get; set; } = 1;
}
