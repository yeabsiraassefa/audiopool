using AudioPool.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using AudioPool.Models.InputModels;
using AudioPool.WebApi.Attributes;

namespace AudioPool.WebApi.Controllers;

[ApiController]
[Route("api/genres")] // an attribute that enables API-specific behavior for the controller.
public class GenresController : ControllerBase {
    private readonly IGenreService _service;

    // Recieve the genre service through dependency injection.
    public GenresController(IGenreService service) {
        _service = service;
    }

    // Get /api/genres
    [HttpGet]
    public IActionResult GetAll() {
        var genres = _service.GetAll();

        // Return HTTP 200 with the genre Dtos as JSON.
        return Ok(genres);
    }

    // Get /api/genres/1
    [HttpGet("{id:int}")]
    public IActionResult GetById(int id) {
        var genre = _service.GetById(id);

        // Return HTTP 404 if the requested genre does not exist
        if (genre == null) {
            return NotFound();
        }

        return Ok(genre);
    }

    // POST /api/genres
    [HttpPost]
    [ApiToken] // runs the token check we wrote
    public IActionResult Create([FromBody] GenreInputModel input) { // it reads from the json requestbody and turn it into a GenreInputModel object.
        // The service creates the genre and returns a DTO with links
        var genre = _service.Create(input);

        // Return HTTP 201 with the DTO and a Location header
        // pointing to the endpoint where the new genre can be fetched.
        return CreatedAtAction(nameof(GetById), new { id = genre.Id}, genre);
    }
}