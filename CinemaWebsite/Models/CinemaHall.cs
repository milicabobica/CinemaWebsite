using System.ComponentModel.DataAnnotations;

namespace CinemaWebsite.Models;

public enum HallType
{
    Standard,
    IMAX,
    VIP,
    ThreeD,
    FourDX
}

public class CinemaHall
{
    public int Id { get; set; }

    [Required]
    [StringLength(100)]
    [Display(Name = "Name")]
    public string Name { get; set; } = string.Empty;

    [Range(1, 100)]
    [Display(Name = "Number")]
    public int Number { get; set; }

    [Range(1, 5000)]
    [Display(Name = "Capacity")]
    public int Capacity { get; set; }

    public HallType HallType { get; set; } = HallType.Standard;

    [Display(Name = "Description")]
    public string? Description { get; set; }

    [Display(Name = "IsAvailable")]
    public bool IsAvailable { get; set; } = true;

    public ICollection<Seat> Seats { get; set; } = new List<Seat>();

    public ICollection<Screening> Screenings { get; set; } = new List<Screening>();
}
