using System.ComponentModel.DataAnnotations;

namespace ExpressVoiture.Models.ViewModels.Admin;

public class VehicleCreateViewModel
{
    [Range(1, int.MaxValue, ErrorMessage = "Veuillez sélectionner une marque.")]
    public int BrandId { get; set; }
    
    [Range(1, int.MaxValue, ErrorMessage = "Veuillez sélectionner un modèle.")]
    public int ModelId { get; set; }

    [StringLength(17, ErrorMessage = "Le VIN ne peut pas dépasser 17 caractères.")]
    public string? Vin { get; set; }

    [Range(1990, int.MaxValue, ErrorMessage = "L'année minimale est 1990.")]
    public int Year { get; set; }

    [StringLength(20, ErrorMessage = "La version ne peut pas dépasser 20 caractères.")]
    public string? Version { get; set; }

    [Range(0.01, 999999.99, ErrorMessage = "Le prix d'achat est invalide (999'999.99 € max).")]
    public decimal PurchasePrice { get; set; }

    [DataType(DataType.Date)]
    public DateOnly PurchaseDate { get; set; }

    public bool IsAvailableForSale { get; set; }

    [DataType(DataType.Date)]
    public DateOnly? AvailabilityDate { get; set; }

    public List<AdminOptionViewModel> BrandOptions { get; set; } = [];

    public List<AdminModelOptionViewModel> ModelOptions { get; set; } = [];

    public List<int> YearOptions { get; set; } = [];

}
