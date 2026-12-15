using AudioPool.Models.Entities;
using AudioPool.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace AudioPool.Repositories;

// Implements the operations declared in IGenreRepository.
public class GenreRepository : IGenreRepository {
    private readonly AudioPoolDbContext _context;

    // Dependcy injection supplies our configured database context.
    public GenreRepository(AudioPoolDbContext context) {
        _context = context;
    }

    public IEnumerable<Genre> GetAll() {
        return _context.Genres
            // These results are only for reading, so tracking isnt needed.
            .AsNoTracking()
            // Load realted artists for counts and navigation links.
            .Include(Genre => Genre.Artists)
            .OrderBy(Genre => Genre.Id)
            // Execute the query and return the results as a list.
            .ToList();
    }

    public Genre? GetById(int id) {
        return _context.Genres
            .AsNoTracking()
            .Include(genre => genre.Artists)
            // Return the matching genre, or null if it does not exist
            .FirstOrDefault(genre => genre.Id == id);
    }

    public Genre Create(Genre genre) {
        // Mark the new genre for insertion
        _context.Genres.Add(genre);

        // Execute the database insert
        _context.SaveChanges();

        // The generated database ID is now available on this object
        return genre;
    }
}