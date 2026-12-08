using System.ComponentModel.DataAnnotations;

namespace CinemaWebsite.Models;

public class Screening
{
    public int Id { get; set; }

    [Required]
    [Display(Name = "MovieId")]
    public int MovieId { get; set; }

    public Movie Movie { get; set; } = null!;

    [Required]
    [Display(Name = "CinemaHallId")]
    public int CinemaHallId { get; set; }

    public CinemaHall CinemaHall { get; set; } = null!;

    // StartTime and EndTime store cinema-local (Europe/Skopje) wall-clock times.
    [Required]
    [Display(Name = "StartTime")]
    public DateTime StartTime { get; set; }

    [Required]
    [Display(Name = "EndTime")]
    public DateTime EndTime { get; set; }

    [Range(0.01, 10000)]
    [Display(Name = "Price")]
    public decimal Price { get; set; }

    [Required]
    [StringLength(50)]
    [Display(Name = "Language")]
    public string Language { get; set; } = string.Empty;

    [StringLength(50)]
    [Display(Name = "SubtitleLanguage")]
    public string? SubtitleLanguage { get; set; }

    public ICollection<Reservation> Reservations { get; set; } = new List<Reservation>();
}
