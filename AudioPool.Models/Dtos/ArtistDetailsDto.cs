namespace AudioPool.Models.Dtos;

// Inherits the basic artist properties and Links
// Adds related albums and genres.
public class ArtistDetailsDto : ArtistDto
{
    // A sequence of song DTOs that we can loop through.
    // Starts as an empty list instead of null.
    public IEnumerable<AlbumDto> Albums { get; set; } = new List<AlbumDto>();
    public IEnumerable<GenreDto> Genres { get; set; } = new List<GenreDto>();
}