using System.ComponentModel.DataAnnotations;

namespace ExpressVoiture.Models.ViewModels.Admin
{
    public class RepairTypeFormViewModel
    {
        public int? Id { get; set; }

        [Required(ErrorMessage = "Le nom est obligatoire.")]
        [StringLength(
            100,
            ErrorMessage = "Le nom ne peut pas dépasser 100 caractères.")]
        public string Name { get; set; } = string.Empty;
    }
}