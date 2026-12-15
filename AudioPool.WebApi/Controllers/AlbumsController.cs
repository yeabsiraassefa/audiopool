using AudioPool.Models.InputModels;
using AudioPool.Services.Interfaces;
using AudioPool.WebApi.Attributes;
using Microsoft.AspNetCore.Mvc;

namespace AudioPool.WebApi.Controllers;

[ApiController]
[Route("api/albums")]
public class AlbumsController : ControllerBase
{
    private readonly IAlbumService _service;

    public AlbumsController(IAlbumService service)
    {
        _service = service;
    }

    // GET /api/albums/3
    [HttpGet("{id:int}")]
    public IActionResult GetById(int id)
    {
        var album = _service.GetById(id);

        if (album == null)
        {
            return NotFound();
        }

        return Ok(album);
    }

    // GET /api/albums/3/songs
    [HttpGet("{id:int}/songs")]
    public IActionResult GetSongs(int id)
    {
        var songs = _service.GetSongs(id);

        // An existing album with no songs returns an empty array.
        if (songs == null)
        {
            return NotFound();
        }

        return Ok(songs);
    }

    // POST /api/albums
    [HttpPost]
    [ApiToken]
    public IActionResult Create([FromBody] AlbumInputModel input)
    {
        var album = _service.Create(input);

        // The service returns null if a requested artist doesn't exist.
        if (album == null)
        {
            return NotFound(new
            {
                message = "One or more specified artists were not found."
            });
        }

        // Return the created album and its resource URL.
        return CreatedAtAction(
            nameof(GetById),
            new { id = album.Id },
            album);
    }

    // DELETE /api/albums/13
    [HttpDelete("{id:int}")]
    [ApiToken]
    public IActionResult Delete(int id)
    {
        var deleted = _service.Delete(id);

        if (!deleted)
        {
            return NotFound();
        }

        // Deletion succeeded.
        return NoContent();
    }
}