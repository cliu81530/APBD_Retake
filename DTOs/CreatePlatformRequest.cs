using System.ComponentModel.DataAnnotations;

namespace RetakeTest1.DTOs;

public class CreatePlatformRequest
{
    [Required][MaxLength(10)]
    public string Code { get; set; } = null!;

    [Required][MaxLength(100)]
    public string Name { get; set; } = null!;

    public List<CreatePlatformMovieRequest> Movies { get; set; } = new List<CreatePlatformMovieRequest>();
}