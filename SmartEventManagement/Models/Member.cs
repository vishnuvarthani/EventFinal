using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SmartEventManagement.Models;

public class Member
{
    public int Id { get; set; }

    [Required]
    [MaxLength(120)]
    public string FullName { get; set; } = string.Empty;

    [Required]
    [MaxLength(160)]
    public string Email { get; set; } = string.Empty;

    [Required]
    [MaxLength(300)]
    public string PasswordHash { get; set; } = string.Empty;

    [Required]
    [MaxLength(40)]
    public string PhoneNumber { get; set; } = string.Empty;

    [Required]
    [MaxLength(20)]
    public string Role { get; set; } = "Member";

    [MaxLength(200)]
    public string PreferencesSerialized { get; set; } = string.Empty;

    public DateTime RegisteredOn { get; set; } = DateTime.UtcNow;

    public List<TicketBooking> Bookings { get; set; } = [];
    public List<EventReview> Reviews { get; set; } = [];

    [NotMapped]
    public List<EventCategory> Preferences
    {
        get => string.IsNullOrWhiteSpace(PreferencesSerialized)
            ? []
            : PreferencesSerialized.Split(',', StringSplitOptions.RemoveEmptyEntries)
                .Select(value => Enum.TryParse<EventCategory>(value, out var category) ? category : (EventCategory?)null)
                .Where(category => category.HasValue)
                .Select(category => category!.Value)
                .Distinct()
                .ToList();
        set => PreferencesSerialized = string.Join(",", value.Distinct());
    }
}
