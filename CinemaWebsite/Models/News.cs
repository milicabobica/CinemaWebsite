using System.ComponentModel.DataAnnotations;

namespace CinemaWebsite.Models;
//najava na glavna strana
public class News
{
    public int Id { get; set; }

    [Required]
    [StringLength(200)]
    [Display(Name = "Title")]
    public string Title { get; set; } = string.Empty;

    [Required]
    [StringLength(500)]
    [Display(Name = "Summary")]
    public string Summary { get; set; } = string.Empty;

    [Required]
    [Display(Name = "Content")]
    public string Content { get; set; } = string.Empty;

    public string? ImageUrl { get; set; }

    [Required]
    [Display(Name = "PublishedDate")]
    public DateTime PublishedDate { get; set; } = DateTime.UtcNow;

    [Required]
    [StringLength(100)]
    [Display(Name = "Author")]
    public string Author { get; set; } = string.Empty;

    [Display(Name = "IsPublished")]
    public bool IsPublished { get; set; } = false;

    [Display(Name = "TitleMk")]
    [StringLength(200)]
    public string? TitleMk { get; set; }

    [System.ComponentModel.DataAnnotations.Schema.NotMapped]
    public string LocalizedTitle => CinemaWebsite.Localization.ContentLanguage.Select(Title, TitleMk);

    [Display(Name = "SummaryMk")]
    [StringLength(500)]
    public string? SummaryMk { get; set; }

    [System.ComponentModel.DataAnnotations.Schema.NotMapped]
    public string LocalizedSummary => CinemaWebsite.Localization.ContentLanguage.Select(Summary, SummaryMk);

    [Display(Name = "ContentMk")]
    public string? ContentMk { get; set; }

    [System.ComponentModel.DataAnnotations.Schema.NotMapped]
    public string LocalizedContent => CinemaWebsite.Localization.ContentLanguage.Select(Content, ContentMk);
}
