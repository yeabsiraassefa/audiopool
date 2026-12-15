using AudioPool.Models.Entities;

namespace AudioPool.Repositories.Interfaces;

public interface IAlbumRepository
{
    Album? GetById(int id);

    // Find existing artists to connect to a new album.
    IEnumerable<Artist> GetArtistsByIds(IEnumerable<int> artistIds);

    Album Create(Album album);
    void Delete(Album album);
}