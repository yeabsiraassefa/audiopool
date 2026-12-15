using AudioPool.Models.Entities;

namespace AudioPool.Repositories.Interfaces;

public interface IArtistRepository
{
    IEnumerable<Artist> GetAll();
    Artist? GetById(int id);
    Artist Create(Artist artist);

    // Save changes made to an artist loaded by this repository.
    void SaveChanges();

    // Find a genre so we can link it to an artist.
    Genre? GetGenreById(int genreId);
}