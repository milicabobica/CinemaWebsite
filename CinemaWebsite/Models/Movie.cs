using System.ComponentModel.DataAnnotations;

namespace CinemaWebsite.Models;

// public enum MovieStatus
// {
//     NowShowing,
//     ComingSoon,
//     Finished
// }

public class Movie
{
    public int Id { get; set; }

    [Microsoft.Build.Framework.Required]
    [StringLength(150)]
    [Display(Name = "Title")]
    public string Title { get; set; } = string.Empty;

    [Microsoft.Build.Framework.Required]
    [Display(Name = "Description")]
    public string Description { get; set; } = string.Empty;

    [Display(Name = "PosterUrl")]
    public string? PosterUrl { get; set; }

    [Display(Name = "TrailerUrl")]
    public string? TrailerUrl { get; set; }

    [Range(1, 500)]
    [Display(Name = "Duration")]
    public int Duration { get; set; }

    [Microsoft.Build.Framework.Required]
    [Display(Name = "ReleaseDate")]
    public DateTime ReleaseDate { get; set; }

    [Microsoft.Build.Framework.Required]
    [StringLength(100)]
    [Display(Name = "Director")]
    public string Director { get; set; } = string.Empty;

    [Display(Name = "Cast")]
    public string? Cast { get; set; }

    [Microsoft.Build.Framework.Required]
    [StringLength(50)]
    [Display(Name = "Language")]
    public string Language { get; set; } = string.Empty;

    [StringLength(50)]
    [Display(Name = "SubtitleLanguage")]
    public string? SubtitleLanguage { get; set; }

    [Microsoft.Build.Framework.Required]
    [StringLength(20)]
    [Display(Name = "AgeRating")]
    public string AgeRating { get; set; } = string.Empty;

    [Range(0, 10)]
    [Display(Name = "Rating")]
    public double Rating { get; set; }

    // public MovieStatus Status { get; set; } = MovieStatus.ComingSoon;

    public ICollection<MovieGenre> MovieGenres { get; set; } = new List<MovieGenre>();

    public ICollection<Screening> Screenings { get; set; } = new List<Screening>();

    [Display(Name = "DescriptionMk")]
    public string? DescriptionMk { get; set; }

    [System.ComponentModel.DataAnnotations.Schema.NotMapped]
    public string LocalizedDescription => CinemaWebsite.Localization.ContentLanguage.Select(Description, DescriptionMk);
}
