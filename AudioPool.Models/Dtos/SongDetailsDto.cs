namespace AudioPool.Models.Dtos;

// Inherits Id, Name, Duration, and Links.
// Adds album information and the song's position on the album.
public class SongDetailsDto : SongDto // we inherit from SongDto
{
    // Our mapping code will assign the album before returning this DTO.
    public AlbumDto Album { get; set; } = null!;

    public int TrackNumberOnAlbum { get; set; }
}