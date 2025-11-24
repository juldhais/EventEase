using System.ComponentModel.DataAnnotations;

namespace EventEase.Models;

public class Registration
{
    [Required(ErrorMessage = "Full name is required")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Name must be between 2 and 100 characters")]
    public string FullName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Email is required")]
    [EmailAddress(ErrorMessage = "Invalid email address")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Phone number is required")]
    [Phone(ErrorMessage = "Invalid phone number")]
    [RegularExpression(@"^\+?[\d\s\-\(\)]+$", ErrorMessage = "Invalid phone number format")]
    public string Phone { get; set; } = string.Empty;

    [Required(ErrorMessage = "Please select number of tickets")]
    [Range(1, 10, ErrorMessage = "You can register for 1 to 10 tickets")]
    public int NumberOfTickets { get; set; } = 1;

    public string? SpecialRequirements { get; set; }

    public int EventId { get; set; }
    public string? EventName { get; set; }
    public DateTime RegistrationDate { get; set; } = DateTime.Now;
}
