namespace AudioPool.Models.Dtos;

// Inherits Id, Name and Links from GenreDto
// Adds the number of artists connected to this genre.
public class GenreDetailsDto: GenreDto {
    public int NumberOfArtists { get; set; }
}