using AudioPool.Models.Entities;

namespace AudioPool.Repositories.Interfaces;

// Defines the operations a genre repository must provide.
public interface IGenreRepository
{
    IEnumerable<Genre> GetAll();
    Genre? GetById(int id);
    Genre Create(Genre genre);
}