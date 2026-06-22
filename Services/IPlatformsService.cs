namespace RetakeTest1.Services;
using RetakeTest1.DTOs;
public interface IPlatformsService
{
    public Task<List<PlatformRespond>>  GetAllPlatforms(string platformName );
    
    public Task CreatePlatform(CreatePlatformRequest request);
}