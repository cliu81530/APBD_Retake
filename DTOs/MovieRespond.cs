using System.ComponentModel.DataAnnotations;

namespace RetakeTest1.DTOs;

public class MovieRespond
{
    public int  Id { get; set; }
    [Required][MaxLength(200)]
    public string Title { get; set; } = null!;

    [Required] [MaxLength(500)] public string Plot { get; set; } = null!;

    public string Category { get; set; } = null!;
    public decimal RentalPrice { get; set; }
    public string Studio { get; set; } = null!;
    public int LicenseCount { get; set; }
    public decimal PricePerLicense{get; set;}
    
}