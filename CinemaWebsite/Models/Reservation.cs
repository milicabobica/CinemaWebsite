using System.ComponentModel.DataAnnotations;

namespace CinemaWebsite.Models;

public enum ReservationStatus
{
    Pending,
    Confirmed,
    Cancelled
}

public class Reservation
{
    public static readonly TimeSpan PendingDuration = TimeSpan.FromMinutes(10);

    public int Id { get; set; }

    public string? UserId { get; set; }

    [EmailAddress]
    [Display(Name = "ReservationEmail")]
    public string? ReservationEmail { get; set; }

    public ApplicationUser? User { get; set; }

    [Required]
    [Display(Name = "ScreeningId")]
    public int ScreeningId { get; set; }

    public Screening Screening { get; set; } = null!;

    [Required]
    [Display(Name = "ReservationDate")]
    public DateTime ReservationDate { get; set; } = DateTime.UtcNow;

    [Range(1, 100)]
    [Display(Name = "NumberOfTickets")]
    public int NumberOfTickets { get; set; }

    [Range(0, 100000)] public decimal TotalPrice { get; set; }

    public ICollection<ReservationSeat> ReservationSeats { get; set; } = new List<ReservationSeat>();

    public ReservationStatus Status { get; set; } = ReservationStatus.Pending;

    public DateTime? ExpiresAtUtc { get; set; }
}
