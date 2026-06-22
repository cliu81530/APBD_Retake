using System.ComponentModel.DataAnnotations;

namespace RetakeTest1.DTOs;

public class PlatformRespond
{
    [Required][MaxLength(10)]
    public string Code { get; set; } = null!;
    [Required][MaxLength(100)]
    public string Name { get; set; } = null!;

    public List<MovieRespond> Movies { get; set; } = new List<MovieRespond>();

}