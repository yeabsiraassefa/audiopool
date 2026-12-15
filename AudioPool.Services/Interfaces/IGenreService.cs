using AudioPool.Models.Dtos;
using AudioPool.Models.InputModels;

namespace AudioPool.Services.Interfaces;

// Operations available to the genre controller.
public interface IGenreService
{
    IEnumerable<GenreDto> GetAll();
    GenreDetailsDto? GetById(int id);
    GenreDto Create(GenreInputModel input);
}