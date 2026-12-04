namespace ExpressVoiture.Interfaces;

public interface IMediaStorageService
{
    Task<string> SaveAsync(IFormFile file, int vehicleId);

    Task DeleteAsync(string? url);
}
