// Models/Event.cs - Event data model with validation
using System.ComponentModel.DataAnnotations;

namespace blazor_app.Models;

public class Event
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Event name is required")]
    [StringLength(100, MinimumLength = 3, ErrorMessage = "Name must be between 3 and 100 characters")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Date is required")]
    public DateTime Date { get; set; } = DateTime.Now.AddDays(7);

    [Required(ErrorMessage = "Location is required")]
    [StringLength(200, ErrorMessage = "Location cannot exceed 200 characters")]
    public string Location { get; set; } = string.Empty;

    [StringLength(1000, ErrorMessage = "Description cannot exceed 1000 characters")]
    public string Description { get; set; } = string.Empty;

    [Range(1, 10000, ErrorMessage = "Capacity must be between 1 and 10,000")]
    public int Capacity { get; set; } = 100;

    public string ImageUrl { get; set; } = "https://via.placeholder.com/400x200?text=Event";

    public bool IsActive { get; set; } = true;

    public List<Registration> Registrations { get; set; } = new();
}

public class Registration
{
    public int Id { get; set; }
    public int EventId { get; set; }
    public string UserName { get; set; } = string.Empty;
    public string UserEmail { get; set; } = string.Empty;
    public DateTime RegistrationDate { get; set; } = DateTime.Now;
    public bool IsAttended { get; set; } = false;
}
