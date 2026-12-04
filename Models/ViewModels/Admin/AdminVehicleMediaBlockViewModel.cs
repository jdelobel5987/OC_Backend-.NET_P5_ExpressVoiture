namespace ExpressVoiture.Models.ViewModels.Admin;

public class AdminVehicleMediaBlockViewModel
{
    public int? VehicleId { get; set; }
    public List<AdminVehicleMediaViewModel> Medias { get; init; } = [];
}
