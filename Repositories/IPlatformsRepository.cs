namespace RetakeTest1.Repositories;
using RetakeTest1.DTOs;
public interface IPlatformsRepository
{
    public Task<List<PlatformRespond>>  GetAllPlatforms(string platformName );
    
    public Task CreatePlatform(CreatePlatformRequest request);
}