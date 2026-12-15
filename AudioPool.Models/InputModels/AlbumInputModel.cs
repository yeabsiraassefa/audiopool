using System.ComponentModel.DataAnnotations;

namespace AudioPool.Models.InputModels;

public class AlbumInputModel {
    [Required]
    [MinLength(3)]
    public string Name { get; set; } = "";

    [Required]
    public DateTime? ReleaseDate { get; set; }

    // IDs of the artists to connect to the album.
    [Required]
    public IEnumerable<int>? ArtistIds { get; set; }

    [Url]
    public string? CoverImageUrl { get; set; }

    [MinLength(10)]
    public string? Description { get; set; }
}