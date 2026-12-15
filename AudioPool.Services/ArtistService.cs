using AudioPool.Models;
using AudioPool.Models.Dtos;
using AudioPool.Models.Entities;
using AudioPool.Models.InputModels;
using AudioPool.Repositories.Interfaces;
using AudioPool.Services.Interfaces;

namespace AudioPool.Services;

public class ArtistService : IArtistService
{
    private readonly IArtistRepository _repository;

    public ArtistService(IArtistRepository repository)
    {
        _repository = repository;
    }

    // pageNumber = which page the client wants, pageSize how many artists fit on each page
    public Envelope<ArtistDto> GetAll(int pageNumber, int pageSize) 
    {
        // Prevent invalid paging values and division by zero.
        if (pageNumber < 1 || pageSize < 1)
        {
            throw new ArgumentOutOfRangeException(
                nameof(pageNumber),
                "Page number and page size must both be at least 1.");
        }

        // fetch the artists and turn them into Dtos
        var artists = _repository.GetAll()
            .Select(artist => ToDto(artist))
            .ToList();

        // The supplied Envelope class selects the page and calculates MaxPages.
        return new Envelope<ArtistDto>(pageNumber, pageSize, artists);
    }

    public ArtistDetailsDto? GetById(int id)
    {
        var artist = _repository.GetById(id);

        if (artist == null)
        {
            return null;
        }

        var dto = new ArtistDetailsDto
        {
            Id = artist.Id,
            Name = artist.Name,
            Bio = artist.Bio,
            CoverImageUrl = artist.CoverImageUrl,
            DateOfStart = artist.DateOfStart,

            // Convert related entities into basic DTOs.
            Albums = artist.Albums
                .OrderBy(album => album.Id)
                .Select(album => ToAlbumDto(album))
                .ToList(),

            Genres = artist.Genres
                .OrderBy(genre => genre.Id)
                .Select(genre => new GenreDto
                {
                    Id = genre.Id,
                    Name = genre.Name
                })
                .ToList()
        };

        AddLinks(dto, artist);
        return dto;
    }

    public IEnumerable<AlbumDto>? GetAlbums(int id)
    {
        var artist = _repository.GetById(id);

        // Null means the artist does not exist.
        // An empty list means the artist exists but has no albums.
        if (artist == null)
        {
            return null;
        }

        return artist.Albums
            .OrderBy(album => album.Id)
            .Select(album => ToAlbumDto(album))
            .ToList();
    }

    public ArtistDto Create(ArtistInputModel input)
    {
        var artist = new Artist
        {
            Name = input.Name,
            Bio = input.Bio,
            CoverImageUrl = input.CoverImageUrl,

            // Required input validation runs before the controller action.
            DateOfStart = input.DateOfStart!.Value,

            DateCreated = DateTime.UtcNow,
            ModifiedBy = "AudioPoolAdmin"
        };

        var createdArtist = _repository.Create(artist);
        return ToDto(createdArtist);
    }

    public bool Update(int id, ArtistInputModel input)
    {
        var artist = _repository.GetById(id);

        if (artist == null)
        {
            return false;
        }

        // Change the tracked entity's editable properties.
        artist.Name = input.Name;
        artist.Bio = input.Bio;
        artist.CoverImageUrl = input.CoverImageUrl;
        artist.DateOfStart = input.DateOfStart!.Value;
        artist.DateModified = DateTime.UtcNow;
        artist.ModifiedBy = "AudioPoolAdmin";

        // EF Core detects and saves the changes.
        _repository.SaveChanges();
        return true;
    }

    public bool LinkGenre(int artistId, int genreId)
    {
        var artist = _repository.GetById(artistId);
        var genre = _repository.GetGenreById(genreId);

        // Both resources must exist before we connect them.
        if (artist == null || genre == null)
        {
            return false;
        }

        // Repeating the request must not create a duplicate connection.
        if (artist.Genres.Any(existing => existing.Id == genreId))
        {
            return true;
        }

        // EF Core turns this into an insertion in ArtistGenre.
        artist.Genres.Add(genre);
        artist.DateModified = DateTime.UtcNow;
        artist.ModifiedBy = "AudioPoolAdmin";

        _repository.SaveChanges();
        return true;
    }

    private static ArtistDto ToDto(Artist artist)
    {
        // Shared mapping used when listing and creating artists.
        var dto = new ArtistDto
        {
            Id = artist.Id,
            Name = artist.Name,
            Bio = artist.Bio,
            CoverImageUrl = artist.CoverImageUrl,
            DateOfStart = artist.DateOfStart
        };

        AddLinks(dto, artist);
        return dto;
    }

    private static void AddLinks(ArtistDto dto, Artist artist)
    {
        dto.Links.AddReference("self", $"/api/artists/{artist.Id}");
        dto.Links.AddReference("edit", $"/api/artists/{artist.Id}");
        dto.Links.AddReference("delete", $"/api/artists/{artist.Id}");
        dto.Links.AddReference("albums", $"/api/artists/{artist.Id}/albums");

        dto.Links.AddListReference(
            "genres",
            artist.Genres.Select(genre => $"/api/genres/{genre.Id}"));
    }

    private static AlbumDto ToAlbumDto(Album album)
    {
        var dto = new AlbumDto
        {
            Id = album.Id,
            Name = album.Name,
            ReleaseDate = album.ReleaseDate,
            CoverImageUrl = album.CoverImageUrl,
            Description = album.Description
        };

        dto.Links.AddReference("self", $"/api/albums/{album.Id}");
        dto.Links.AddReference("delete", $"/api/albums/{album.Id}");
        dto.Links.AddReference("songs", $"/api/albums/{album.Id}/songs");

        dto.Links.AddListReference(
            "artists",
            album.Artists.Select(artist => $"/api/artists/{artist.Id}"));

        return dto;
    }
}