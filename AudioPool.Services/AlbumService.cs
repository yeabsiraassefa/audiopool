using AudioPool.Models;
using AudioPool.Models.Dtos;
using AudioPool.Models.Entities;
using AudioPool.Models.InputModels;
using AudioPool.Repositories.Interfaces;
using AudioPool.Services.Interfaces;

namespace AudioPool.Services;

public class AlbumService : IAlbumService
{
    private readonly IAlbumRepository _repository;

    public AlbumService(IAlbumRepository repository)
    {
        _repository = repository;
    }

    public AlbumDetailsDto? GetById(int id)
    {
        var album = _repository.GetById(id);

        if (album == null)
        {
            return null;
        }

        var dto = new AlbumDetailsDto
        {
            Id = album.Id,
            Name = album.Name,
            ReleaseDate = album.ReleaseDate,
            CoverImageUrl = album.CoverImageUrl,
            Description = album.Description,

            // Return basic artist information inside the album response.
            Artists = album.Artists
                .OrderBy(artist => artist.Id)
                .Select(artist => new ArtistDto
                {
                    Id = artist.Id,
                    Name = artist.Name,
                    Bio = artist.Bio,
                    CoverImageUrl = artist.CoverImageUrl,
                    DateOfStart = artist.DateOfStart
                })
                .ToList(),

            Songs = album.Songs
                .OrderBy(song => song.Id)
                .Select(song => ToSongDto(song))
                .ToList()
        };

        AddLinks(dto, album);
        return dto;
    }

    public IEnumerable<SongDto>? GetSongs(int id)
    {
        var album = _repository.GetById(id);

        // Missing album: null. Existing empty album: empty list.
        if (album == null)
        {
            return null;
        }

        return album.Songs
            .OrderBy(song => song.Id)
            .Select(song => ToSongDto(song))
            .ToList();
    }

    public AlbumDto? Create(AlbumInputModel input)
    {
        // Remove duplicate artist IDs before looking them up.
        var artistIds = input.ArtistIds!.Distinct().ToList();
        var artists = _repository.GetArtistsByIds(artistIds).ToList();

        // Every requested artist must exist. Save nothing if one is missing.
        if (artists.Count != artistIds.Count)
        {
            return null;
        }

        var album = new Album
        {
            Name = input.Name,
            ReleaseDate = input.ReleaseDate!.Value,
            CoverImageUrl = input.CoverImageUrl,
            Description = input.Description,
            DateCreated = DateTime.UtcNow,
            ModifiedBy = "AudioPoolAdmin",

            // EF Core creates AlbumArtist rows for these connections.
            Artists = artists
        };

        var createdAlbum = _repository.Create(album);

        var dto = new AlbumDto
        {
            Id = createdAlbum.Id,
            Name = createdAlbum.Name,
            ReleaseDate = createdAlbum.ReleaseDate,
            CoverImageUrl = createdAlbum.CoverImageUrl,
            Description = createdAlbum.Description
        };

        AddLinks(dto, createdAlbum);
        return dto;
    }

    public bool Delete(int id)
    {
        var album = _repository.GetById(id);

        if (album == null)
        {
            return false;
        }

        _repository.Delete(album);
        return true;
    }

    private static void AddLinks(AlbumDto dto, Album album)
    {
        dto.Links.AddReference("self", $"/api/albums/{album.Id}");
        dto.Links.AddReference("delete", $"/api/albums/{album.Id}");
        dto.Links.AddReference("songs", $"/api/albums/{album.Id}/songs");

        dto.Links.AddListReference(
            "artists",
            album.Artists.Select(artist => $"/api/artists/{artist.Id}"));
    }

    private static SongDto ToSongDto(Song song)
    {
        var dto = new SongDto
        {
            Id = song.Id,
            Name = song.Name,
            Duration = song.Duration
        };

        // Navigation links for each song returned by the album endpoints.
        dto.Links.AddReference("self", $"/api/songs/{song.Id}");
        dto.Links.AddReference("edit", $"/api/songs/{song.Id}");
        dto.Links.AddReference("delete", $"/api/songs/{song.Id}");
        dto.Links.AddReference("album", $"/api/albums/{song.AlbumId}");

        return dto;
    }
}