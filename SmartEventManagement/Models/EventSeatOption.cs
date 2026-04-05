using System.ComponentModel.DataAnnotations.Schema;

namespace SmartEventManagement.Models;

public class EventSeatOption
{
    public int Id { get; set; }
    public int CommunityEventId { get; set; }
    public CommunityEvent? CommunityEvent { get; set; }
    public SeatType SeatType { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal Price { get; set; }

    public int Capacity { get; set; }
    public int Reserved { get; set; }

    [NotMapped]
    public int Remaining => Math.Max(0, Capacity - Reserved);
}
