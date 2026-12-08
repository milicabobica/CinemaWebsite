using System.ComponentModel.DataAnnotations;

namespace CinemaWebsite.Models;

public class Service
{
    public int Id { get; set; }

    [Required]
    [StringLength(100)]
    [Display(Name = "Name")]
    public string Name { get; set; } = string.Empty;

    [Required]
    [Display(Name = "Description")]
    public string Description { get; set; } = string.Empty;

    [Display(Name = "NameMk")]
    [StringLength(100)]
    public string? NameMk { get; set; }

    [System.ComponentModel.DataAnnotations.Schema.NotMapped]
    public string LocalizedName => CinemaWebsite.Localization.ContentLanguage.Select(Name, NameMk);

    [Display(Name = "DescriptionMk")]
    public string? DescriptionMk { get; set; }

    [System.ComponentModel.DataAnnotations.Schema.NotMapped]
    public string LocalizedDescription => CinemaWebsite.Localization.ContentLanguage.Select(Description, DescriptionMk);
}
