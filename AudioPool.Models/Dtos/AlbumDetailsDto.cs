namespace AudioPool.Models.Dtos;

// Inherits the basic album properties and Links.
// Adds the artists and songs belonging to this album.
public class AlbumDetailsDto : AlbumDto
{
    public IEnumerable<ArtistDto> Artists { get; set; }
        = new List<ArtistDto>();

    public IEnumerable<SongDto> Songs { get; set; }
        = new List<SongDto>();
}