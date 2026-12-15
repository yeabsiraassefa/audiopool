using AudioPool.Models.InputModels;
using AudioPool.Services.Interfaces;
using AudioPool.WebApi.Attributes;
using Microsoft.AspNetCore.Mvc;

namespace AudioPool.WebApi.Controllers;

[ApiController]
[Route("api/songs")]
public class SongsController : ControllerBase
{
    private readonly ISongService _service;

    public SongsController(ISongService service)
    {
        _service = service;
    }

    // GET /api/songs/37
    [HttpGet("{id:int}")]
    public IActionResult GetById(int id)
    {
        var song = _service.GetById(id);

        if (song == null)
        {
            return NotFound();
        }

        return Ok(song);
    }

    // POST /api/songs
    [HttpPost]
    [ApiToken]
    public IActionResult Create([FromBody] SongInputModel input)
    {
        var song = _service.Create(input);

        if (song == null)
        {
            return NotFound(new
            {
                message = "The specified album was not found."
            });
        }

        return CreatedAtAction(
            nameof(GetById),
            new { id = song.Id },
            song);
    }

    // PUT /api/songs/158
    [HttpPut("{id:int}")]
    [ApiToken]
    public IActionResult Update(int id, [FromBody] SongInputModel input)
    {
        var updated = _service.Update(id, input);

        if (!updated)
        {
            return NotFound(new
            {
                message = "The song or specified album was not found."
            });
        }

        return NoContent();
    }

    // DELETE /api/songs/158
    [HttpDelete("{id:int}")]
    [ApiToken]
    public IActionResult Delete(int id)
    {
        if (!_service.Delete(id))
        {
            return NotFound();
        }

        return NoContent();
    }
}