using System.ComponentModel.DataAnnotations;

namespace CinemaWebsite.Models;

public class Genre
{
    public int Id { get; set; }

    [Required]
    [StringLength(50)]
    [Display(Name = "Name")]
    public string Name { get; set; } = string.Empty;

    public ICollection<MovieGenre> MovieGenres { get; set; } = new List<MovieGenre>();
}
