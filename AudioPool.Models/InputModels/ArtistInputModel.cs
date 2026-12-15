using System.ComponentModel.DataAnnotations;

namespace AudioPool.Models.InputModels;

public class ArtistInputModel {
    [Required]
    [MinLength(3)]
    public string Name { get; set; } = "";

    // Optional, but must contain at least 10 characters if provided
    [MinLength(10)]
    public string? Bio { get; set; }

    // Optional, but must be a valid URL if provided.
    [Url]
    public string? CoverImageUrl { get; set; }

    // Nullable lets validation detect when the client omits the date
    [Required]
    public DateTime? DateOfStart { get; set; }
}