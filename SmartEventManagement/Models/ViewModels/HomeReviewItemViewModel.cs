namespace SmartEventManagement.Models.ViewModels;

public class HomeReviewItemViewModel
{
    public string EventName { get; set; } = string.Empty;
    public string MemberName { get; set; } = string.Empty;
    public string Comment { get; set; } = string.Empty;
    public int Rating { get; set; }
    public DateTime SubmittedOn { get; set; }
}
