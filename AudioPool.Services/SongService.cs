using AudioPool.Models;
using AudioPool.Models.Dtos;
using AudioPool.Models.Entities;
using AudioPool.Models.InputModels;
using AudioPool.Repositories.Interfaces;
using AudioPool.Services.Interfaces;

namespace AudioPool.Services;

public class SongService : ISongService
{
    private readonly ISongRepository _repository;

    public SongService(ISongRepository repository)
    {
        _repository = repository;
    }

    public SongDetailsDto? GetById(int id)
    {
        var song = _repository.GetById(id);

        if (song == null)
        {
            return null;
        }

        var dto = new SongDetailsDto
        {
            Id = song.Id,
            Name = song.Name,
            Duration = song.Duration,

            // Convert the related album into a basic DTO.
            Album = new AlbumDto
            {
                Id = song.Album.Id,
                Name = song.Album.Name,
                ReleaseDate = song.Album.ReleaseDate,
                CoverImageUrl = song.Album.CoverImageUrl,
                Description = song.Album.Description
            },

            // Track order is determined by ascending song ID.
            TrackNumberOnAlbum =
                _repository.GetTrackNumber(song.AlbumId, song.Id)
        };

        AddLinks(dto, song);
        return dto;
    }

    public SongDto? Create(SongInputModel input)
    {
        var album = _repository.GetAlbumById(input.AlbumId!.Value);

        // A song must belong to an existing album.
        if (album == null)
        {
            return null;
        }

        var song = new Song
        {
            Name = input.Name,
            Duration = input.Duration!.Value,
            AlbumId = album.Id,
            Album = album,
            DateCreated = DateTime.UtcNow,
            ModifiedBy = "AudioPoolAdmin"
        };

        var createdSong = _repository.Create(song);

        var dto = new SongDto
        {
            Id = createdSong.Id,
            Name = createdSong.Name,
            Duration = createdSong.Duration
        };

        AddLinks(dto, createdSong);
        return dto;
    }

    public bool Update(int id, SongInputModel input)
    {
        var song = _repository.GetById(id);

        if (song == null)
        {
            return false;
        }

        var album = _repository.GetAlbumById(input.AlbumId!.Value);

        // Check the destination album before changing anything.
        if (album == null)
        {
            return false;
        }

        song.Name = input.Name;
        song.Duration = input.Duration!.Value;

        // Updating AlbumId also allows moving a song to another album.
        song.AlbumId = album.Id;
        song.Album = album;

        song.DateModified = DateTime.UtcNow;
        song.ModifiedBy = "AudioPoolAdmin";

        _repository.SaveChanges();
        return true;
    }

    public bool Delete(int id)
    {
        var song = _repository.GetById(id);

        if (song == null)
        {
            return false;
        }

        _repository.Delete(song);
        return true;
    }

    private static void AddLinks(SongDto dto, Song song)
    {
        dto.Links.AddReference("self", $"/api/songs/{song.Id}");
        dto.Links.AddReference("edit", $"/api/songs/{song.Id}");
        dto.Links.AddReference("delete", $"/api/songs/{song.Id}");
        dto.Links.AddReference("album", $"/api/albums/{song.AlbumId}");
    }
}