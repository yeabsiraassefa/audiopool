using AudioPool.Models.Dtos;
using AudioPool.Models.InputModels;

namespace AudioPool.Services.Interfaces;

public interface IAlbumService
{
    AlbumDetailsDto? GetById(int id);
    IEnumerable<SongDto>? GetSongs(int id);

    // Returns null if a requested artist does not exist.
    AlbumDto? Create(AlbumInputModel input);

    bool Delete(int id);
}