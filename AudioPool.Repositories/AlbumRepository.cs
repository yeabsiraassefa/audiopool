using AudioPool.Models.Entities;
using AudioPool.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace AudioPool.Repositories;

public class AlbumRepository : IAlbumRepository
{
    private readonly AudioPoolDbContext _context;

    public AlbumRepository(AudioPoolDbContext context)
    {
        _context = context;
    }

    public Album? GetById(int id)
    {
        // Load the album and the related data needed for its response.
        return _context.Albums
            .Include(album => album.Artists)
            .Include(album => album.Songs)
            .FirstOrDefault(album => album.Id == id);
    }

    public IEnumerable<Artist> GetArtistsByIds(IEnumerable<int> artistIds)
    {
        var ids = artistIds.Distinct().ToList();

        // Return tracked artists so EF Core links existing records
        // instead of trying to insert new artists.
        return _context.Artists
            .Where(artist => ids.Contains(artist.Id))
            .ToList();
    }

    public Album Create(Album album)
    {
        // Saves the album and its connections to existing artists.
        _context.Albums.Add(album);
        _context.SaveChanges();

        return album;
    }

    public void Delete(Album album)
    {
        // Our cascade relationships also remove the album's songs
        // and AlbumArtist links. The artists themselves remain.
        _context.Albums.Remove(album);
        _context.SaveChanges();
    }
}