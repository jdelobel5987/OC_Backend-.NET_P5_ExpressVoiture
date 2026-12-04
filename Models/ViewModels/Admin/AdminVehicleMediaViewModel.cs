namespace ExpressVoiture.Models.ViewModels.Admin;

public class AdminVehicleMediaViewModel
{
    public int Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public string Url { get; init; } = string.Empty;
    public bool IsPrimary { get; init; }
}
