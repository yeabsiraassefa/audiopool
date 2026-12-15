using System.ComponentModel.DataAnnotations;

namespace AudioPool.Models.InputModels;

public class GenreInputModel {
    // Name must be provided and contain at least 3 cahracters
    [Required]
    [MinLength(3)]
    public string Name { get; set; } = "";
}