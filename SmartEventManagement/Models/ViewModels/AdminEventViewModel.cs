using System.ComponentModel.DataAnnotations;

namespace SmartEventManagement.Models.ViewModels;

public class AdminEventViewModel
{
    public int Id { get; set; }

    [Required]
    public string Name { get; set; } = string.Empty;

    [Required]
    public EventCategory Category { get; set; }

    [Required]
    [Display(Name = "Event date and time")]
    public DateTime EventDate { get; set; } = DateTime.Now.AddDays(7);

    [Required]
    public string Venue { get; set; } = string.Empty;

    [Required]
    public string Organizer { get; set; } = string.Empty;

    [Required]
    public string Description { get; set; } = string.Empty;

    [Display(Name = "Image URL")]
    public string ImageUrl { get; set; } = string.Empty;

    [Display(Name = "Standard price")]
    public decimal StandardPrice { get; set; }

    [Display(Name = "Standard capacity")]
    public int StandardCapacity { get; set; }

    [Display(Name = "Premium price")]
    public decimal PremiumPrice { get; set; }

    [Display(Name = "Premium capacity")]
    public int PremiumCapacity { get; set; }

    [Display(Name = "VIP price")]
    public decimal VipPrice { get; set; }

    [Display(Name = "VIP capacity")]
    public int VipCapacity { get; set; }
}
