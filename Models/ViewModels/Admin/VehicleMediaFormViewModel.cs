using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace ExpressVoiture.Models.ViewModels.Admin;

public class VehicleMediaFormViewModel
{
    public int? Id { get; set; }
    
    [Range(1, int.MaxValue, ErrorMessage = "Veuillez sélectionner un véhicule.")]
    public int VehicleId { get; set; }

    [Required(ErrorMessage = "Le nom est obligatoire.")]
    [StringLength(255, ErrorMessage = "Le nom ne peut pas dépasser 255 caractères.")]
    public string Name { get; set; } = string.Empty;

    public IFormFile? File { get; set; }

    public string? ExistingUrl { get; set; }

    public bool IsPrimary { get; set; }

}
