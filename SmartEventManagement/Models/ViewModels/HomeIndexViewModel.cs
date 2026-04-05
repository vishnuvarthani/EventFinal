namespace SmartEventManagement.Models.ViewModels;

public class HomeIndexViewModel
{
    public List<CommunityEvent> FeaturedEvents { get; set; } = [];
    public List<HomeReviewItemViewModel> RecentReviews { get; set; } = [];
    public int MemberCount { get; set; }
    public int BookingCount { get; set; }
    public int InquiryCount { get; set; }
    public string? MemberName { get; set; }
}
