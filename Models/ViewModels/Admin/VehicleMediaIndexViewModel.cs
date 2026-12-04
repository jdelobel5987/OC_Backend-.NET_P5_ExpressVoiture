namespace ExpressVoiture.Models.ViewModels.Admin;

public class VehicleMediaIndexViewModel
{
    public int? SelectedVehicleId { get; set; }
    public List<AdminVehicleOptionViewModel> VehicleOptions { get; init; } = [];
    public List<VehicleMediaListItemViewModel> Medias { get; init; } = [];
    public VehicleMediaFormViewModel CreateModel { get; set; } = new();
    public VehicleMediaFormViewModel? EditModel { get; set; }
}
