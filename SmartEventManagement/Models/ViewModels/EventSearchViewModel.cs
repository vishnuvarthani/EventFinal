namespace SmartEventManagement.Models.ViewModels;

public class EventSearchViewModel
{
    public string? Keyword { get; set; }
    public EventCategory? Category { get; set; }
    public DateTime? Date { get; set; }
    public string? Location { get; set; }
    public decimal? MaxPrice { get; set; }
    public List<CommunityEvent> Events { get; set; } = [];
}
