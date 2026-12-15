using AudioPool.Models.Dtos;
using AudioPool.Models.InputModels;

namespace AudioPool.Services.Interfaces;

public interface ISongService
{
    SongDetailsDto? GetById(int id);
    SongDto? Create(SongInputModel input);
    bool Update(int id, SongInputModel input);
    bool Delete(int id);
}