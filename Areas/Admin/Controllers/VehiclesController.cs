using ExpressVoiture.Interfaces;
using ExpressVoiture.Models.Entities;
using ExpressVoiture.Models.ViewModels.Admin;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Identity.Client;

namespace ExpressVoiture.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize]
    public class VehiclesController(
        IVehicleAdminService vehicleAdminService) : Controller
    {
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var model = await vehicleAdminService.GetCreateModelAsync();
            
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(VehicleCreateViewModel model)
        {
            if (model.Year > DateTime.Today.Year)
            {
                ModelState.AddModelError(
                    nameof(model.Year),
                    "L'année ne peut pas être dans le futur."
                );
            }
            
            if (model.IsAvailableForSale && model.AvailabilityDate is null)
                ModelState.AddModelError(
                    nameof(model.AvailabilityDate),
                    "Veuillez renseigner la date de disponibilité."
                );
            
            if (!ModelState.IsValid)
            {
                await ReloadOptionsAsync(model);

                return View(model);
            }

            var vehicleId = await vehicleAdminService.CreateAsync(model);

            if (vehicleId is null)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Le véhicule n'a pas pu être créé.");
                
                await ReloadOptionsAsync(model);

                return View(model);
            }

            return RedirectToAction(
                nameof(Created),
                new { vehicleId }
            );
        }

        [HttpGet]
        public IActionResult Created(int vehicleId)
        {
            return View(vehicleId);
        }

        // pour retourner un viewmodel en gardant les choix précédents de marque/modèle
        private async Task ReloadOptionsAsync(
            VehicleCreateViewModel model
        )
        {
            var options = await vehicleAdminService.GetCreateModelAsync();

            model.BrandOptions = options.BrandOptions;
            model.ModelOptions = options.ModelOptions;
            model.YearOptions = options.YearOptions;
        }

    }
}
