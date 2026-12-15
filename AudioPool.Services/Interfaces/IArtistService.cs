using AudioPool.Models;
using AudioPool.Models.Dtos;
using AudioPool.Models.InputModels;

namespace AudioPool.Services.Interfaces;

public interface IArtistService
{
    Envelope<ArtistDto> GetAll(int pageNumber, int pageSize);
    ArtistDetailsDto? GetById(int id);
    IEnumerable<AlbumDto>? GetAlbums(int id);
    ArtistDto Create(ArtistInputModel input);
    bool Update(int id, ArtistInputModel input);
    bool LinkGenre(int artistId, int genreId);
}