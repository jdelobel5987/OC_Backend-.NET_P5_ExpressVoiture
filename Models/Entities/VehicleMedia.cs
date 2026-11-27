using ExpressVoiture.Interfaces;

namespace ExpressVoiture.Models.Entities;

public class VehicleMedia : IEntity
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Url { get; set; } = string.Empty;
    public bool IsPrimary { get; set; }

    // Foreign Key
    public int VehicleId { get; set; }

    // Navigation
    public Vehicle Vehicle { get; set; } = null!;
}
