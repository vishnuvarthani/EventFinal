namespace SmartEventManagement.Models.ViewModels;

public class AdminDashboardViewModel
{
    public List<CommunityEvent> Events { get; set; } = [];
    public List<Member> Members { get; set; } = [];
    public List<GuestInquiry> Inquiries { get; set; } = [];
}
