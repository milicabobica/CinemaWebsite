using System.ComponentModel.DataAnnotations;

namespace CinemaWebsite.Models;

public class Employee
{
    public int Id { get; set; }

    [Required]
    [StringLength(50)]
    [Display(Name = "FirstName")]
    public string FirstName { get; set; } = string.Empty;

    [Required]
    [StringLength(50)]
    [Display(Name = "LastName")]
    public string LastName { get; set; } = string.Empty;

    [Required]
    [StringLength(100)]
    [Display(Name = "Position")]
    public string Position { get; set; } = string.Empty;

    [EmailAddress]
    [StringLength(150)]
    [Display(Name = "Email")]
    public string? Email { get; set; }

    [Phone]
    [StringLength(30)]
    [Display(Name = "Phone")]
    public string? Phone { get; set; }

    [Display(Name = "PhotoUrl")]
    public string? PhotoUrl { get; set; }
}
