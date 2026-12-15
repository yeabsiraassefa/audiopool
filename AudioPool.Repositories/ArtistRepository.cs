using AudioPool.Models.Entities;
using AudioPool.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace AudioPool.Repositories;

public class ArtistRepository : IArtistRepository
{
    private readonly AudioPoolDbContext _context;

    public ArtistRepository(AudioPoolDbContext context)
    {
        _context = context;
    }

    public IEnumerable<Artist> GetAll()
    {
        return _context.Artists
            .AsNoTracking()
            .Include(artist => artist.Genres)

            // The assignment requires newest starting dates first.
            .OrderByDescending(artist => artist.DateOfStart)

            // Keep ordering predictable when starting dates are equal.
            .ThenBy(artist => artist.Id)
            .ToList();
    }

    public Artist? GetById(int id)
    {
        return _context.Artists
            .Include(artist => artist.Genres)
            .Include(artist => artist.Albums)
                // Load each album's artists for its navigation links.
                .ThenInclude(album => album.Artists)

            // Keep tracking enabled because this lookup also supports updates.
            .FirstOrDefault(artist => artist.Id == id);
    }

    public Artist Create(Artist artist)
    {
        _context.Artists.Add(artist);
        _context.SaveChanges();

        return artist;
    }

    public Genre? GetGenreById(int genreId)
    {
        // Load a tracked genre that can be connected to an artist.
        return _context.Genres
            .FirstOrDefault(genre => genre.Id == genreId);
    }

    public void SaveChanges()
    {
        // Persist tracked property changes and relationship changes.
        _context.SaveChanges();
    }
}