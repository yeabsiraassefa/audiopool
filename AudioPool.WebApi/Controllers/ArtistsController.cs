using AudioPool.Models.InputModels;
using AudioPool.Services.Interfaces;
using AudioPool.WebApi.Attributes;
using Microsoft.AspNetCore.Mvc;

namespace AudioPool.WebApi.Controllers;

[ApiController]
[Route("api/artists")]
public class ArtistsController : ControllerBase
{
    private readonly IArtistService _service;

    public ArtistsController(IArtistService service)
    {
        _service = service;
    }

    // GET /api/artists?pageNumber=1&pageSize=25
    [HttpGet]
    public IActionResult GetAll(
        // [FromQuery] reads the values after ? in a URL
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 25)
    {
        // Reject invalid values before calling the service.
        // Use long arithmetic to prevent overflow in the paging calculation.
        if (pageNumber < 1 || pageSize < 1 ||
            (long)(pageNumber - 1) * pageSize > int.MaxValue)
        {
            return BadRequest(
                "Page number and page size must be positive and within range.");
        }

        return Ok(_service.GetAll(pageNumber, pageSize));
    }

    // GET /api/artists/2
    [HttpGet("{id:int}")]
    public IActionResult GetById(int id)
    {
        var artist = _service.GetById(id);

        if (artist == null)
        {
            return NotFound();
        }

        return Ok(artist);
    }

    // GET /api/artists/2/albums
    [HttpGet("{id:int}/albums")]
    public IActionResult GetAlbums(int id)
    {
        var albums = _service.GetAlbums(id);

        // An unknown artist returns 404.
        // An existing artist with no albums returns an empty array.
        if (albums == null)
        {
            return NotFound();
        }

        return Ok(albums);
    }

    // POST /api/artists
    [HttpPost]
    [ApiToken]
    public IActionResult Create([FromBody] ArtistInputModel input)
    {
        var artist = _service.Create(input);

        return CreatedAtAction(
            nameof(GetById),
            new { id = artist.Id },
            artist);
    }

    // PUT /api/artists/2
    [HttpPut("{id:int}")]
    [ApiToken]
    public IActionResult Update(int id, [FromBody] ArtistInputModel input)
    {
        var updated = _service.Update(id, input);

        if (!updated)
        {
            return NotFound();
        }

        // Update succeeded; no response body is needed.
        return NoContent();
    }

    // PUT /api/artists/2/genres/1
    [HttpPut("{artistId:int}/genres/{genreId:int}")]
    [ApiToken]
    public IActionResult LinkGenre(int artistId, int genreId)
    {
        var linked = _service.LinkGenre(artistId, genreId);

        if (!linked)
        {
            return NotFound();
        }

        // Repeating the request does not create duplicate links.
        return NoContent();
    }
}