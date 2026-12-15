using AudioPool.Models.Entities;

namespace AudioPool.Repositories.Interfaces;

public interface ISongRepository
{
    Song? GetById(int id);
    Album? GetAlbumById(int albumId);
    int GetTrackNumber(int albumId, int songId);
    Song Create(Song song);
    void SaveChanges();
    void Delete(Song song);
}