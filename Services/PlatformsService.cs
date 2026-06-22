namespace RetakeTest1.Services;
using RetakeTest1.Repositories;
using RetakeTest1.DTOs;
public class PlatformsService:IPlatformsService
{
    private readonly IPlatformsRepository _repository;
    
    public PlatformsService(IPlatformsRepository repository)
    {
        _repository = repository;
    }

    public Task<List<PlatformRespond>> GetAllPlatforms(string platformName)
    {
        return _repository.GetAllPlatforms(platformName);
    }

    public async Task CreatePlatform(CreatePlatformRequest request)
    {
        await _repository.CreatePlatform(request);
    }

}