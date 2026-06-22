namespace RetakeTest1.DTOs;

public class CreatePlatformMovieRequest
{
    public int Id { get; set; }
    public int LicenseCount { get; set; }
    public decimal PricePerLicense { get; set; }
}