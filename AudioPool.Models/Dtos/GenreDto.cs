namespace AudioPool.Models.Dtos;

// Public genre information returned by the API.
// Inherits the _links property from HyperMediaModel.
public class GenreDto : HyperMediaModel
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
}