namespace SmartEventManagement.Models.ViewModels;

public class MemberDashboardViewModel
{
    public Member Member { get; set; } = new();
    public List<TicketBooking> Bookings { get; set; } = [];
    public List<EventReview> Reviews { get; set; } = [];
    public List<CommunityEvent> RecommendedEvents { get; set; } = [];
}
