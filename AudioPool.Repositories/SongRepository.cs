using AudioPool.Models.Entities;
using AudioPool.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace AudioPool.Repositories;

public class SongRepository : ISongRepository
{
    private readonly AudioPoolDbContext _context;

    public SongRepository(AudioPoolDbContext context)
    {
        _context = context;
    }

    public Song? GetById(int id)
    {
        // Load the song and its album for the detail response.
        // Keep tracking enabled so the song can also be updated.
        return _context.Songs
            .Include(song => song.Album)
            .FirstOrDefault(song => song.Id == id);
    }

    public Album? GetAlbumById(int albumId)
    {
        // Check that the requested album exists.
        return _context.Albums
            .FirstOrDefault(album => album.Id == albumId);
    }

    public int GetTrackNumber(int albumId, int songId)
    {
        // The supplied data has no stored track-number column.
        // Use ascending song ID as the album's track order.
        return _context.Songs.Count(song =>
            song.AlbumId == albumId && song.Id <= songId);
    }

    public Song Create(Song song)
    {
        _context.Songs.Add(song);
        _context.SaveChanges();

        return song;
    }

    public void SaveChanges()
    {
        // Save changes made to a tracked song.
        _context.SaveChanges();
    }

    public void Delete(Song song)
    {
        // Delete only the song; its album remains.
        _context.Songs.Remove(song);
        _context.SaveChanges();
    }
}