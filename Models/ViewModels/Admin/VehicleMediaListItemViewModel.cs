namespace ExpressVoiture.Models.ViewModels.Admin;

public class VehicleMediaListItemViewModel
{
    public int Id { get; init; }
    public int VehicleId { get; init; }
    public string VehicleName { get; init; } = string.Empty;
    public string Name { get; init; } = string.Empty;
    public string Url { get; init; } = string.Empty;
    public bool IsPrimary { get; init; }
}
