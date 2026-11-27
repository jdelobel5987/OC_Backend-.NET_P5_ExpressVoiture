namespace ExpressVoiture.Models.ViewModels.Admin
{
    public class RepairTypeIndexViewModel
    {
        public List<RepairTypeListItemViewModel> RepairTypes { get; init; } = [];

        public RepairTypeFormViewModel CreateModel { get; set; } = new();

        public RepairTypeFormViewModel? EditModel { get; set; }
    }
}