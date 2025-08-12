using PlatformService.Models;

namespace PlatformService.Repositories;

public interface IPlatformRepository
{
    Task<IEnumerable<Platform>> GetAllPlatformsAsync();
    Task<Platform?> GetPlatformByIdAsync(int id);
    Task CreatePlatformAsync(Platform platform);
    Task<bool> SaveChangesAsync();
}