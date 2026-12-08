using System.ComponentModel.DataAnnotations;

namespace CinemaWebsite.Models;

public class Seat
{
    public int Id { get; set; }

    [Required]
    [Display(Name = "CinemaHallId")]
    public int CinemaHallId { get; set; }
    public CinemaHall CinemaHall { get; set; } = null!;

    [StringLength(2)]
    [Display(Name = "Row")]
    public string Row { get; set; } = string.Empty; // e.g. "A"

    [Display(Name = "Number")]
    public int Number { get; set; } // e.g. 1, 2, 3

    [Display(Name = "IsAvailable")]
    public bool IsAvailable { get; set; } = true;

    public SeatType Type { get; set; } = SeatType.Standard;

    public int? PairSeatId { get; set; }
    public ICollection<ReservationSeat> ReservationSeats { get; set; } = new List<ReservationSeat>();
}
