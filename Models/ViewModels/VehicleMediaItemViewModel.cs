namespace ExpressVoiture.Models.ViewModels;

public class VehicleMediaItemViewModel
{
    public int Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public string Url { get; init; } = string.Empty;
    public bool IsPrimary { get; init; }
}
