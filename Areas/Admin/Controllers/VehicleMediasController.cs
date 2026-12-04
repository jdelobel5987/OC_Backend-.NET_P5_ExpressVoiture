using ExpressVoiture.Interfaces;
using ExpressVoiture.Models.ViewModels.Admin;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ExpressVoiture.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize]
    public class VehicleMediasController(
        IVehicleMediaAdminService mediaAdminService)
        : Controller
    {
        [HttpGet]
        public async Task<IActionResult> Index(
            int? selectedVehicleId,
            int? editId)
        {
            var model =
                await mediaAdminService.GetIndexModelAsync(selectedVehicleId, editId);

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            VehicleMediaFormViewModel model)
        {
            if (model.File is null)
            {
                ModelState.AddModelError(
                    nameof(model.File),
                    "Veuillez sélectionner une image.");
            }
            
            if (!ModelState.IsValid)
            {
                var page =
                    await mediaAdminService.GetIndexModelAsync();

                page.CreateModel = model;

                return View("Index", page);
            }

            var created =
                await mediaAdminService.CreateAsync(model);

            if (!created)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Le média est invalide ou une photo principale existe déjà pour ce véhicule.");

                var page =
                    await mediaAdminService.GetIndexModelAsync();

                page.CreateModel = model;

                return View("Index", page);
            }

            return RedirectToAction(
                nameof(Index),
                new { selectedVehicleId = model.VehicleId }
            );
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            VehicleMediaFormViewModel model)
        {
            if (!ModelState.IsValid)
            {
                var page =
                    await mediaAdminService.GetIndexModelAsync();

                page.EditModel = model;

                return View("Index", page);
            }

            var updated =
                await mediaAdminService.UpdateAsync(model);

            if (!updated)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Le média est invalide ou une photo principale existe déjà pour ce véhicule.");

                var page =
                    await mediaAdminService.GetIndexModelAsync();

                page.EditModel = model;

                return View("Index", page);
            }

            return RedirectToAction(
                nameof(Index),
                new { selectedVehicleId = model.VehicleId }
            );
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted =
                await mediaAdminService.DeleteAsync(id);

            if (!deleted)
            {
                TempData["Error"] =
                    "Le média n'a pas pu être supprimé.";
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SetPrimary(
            int id,
            int? selectedVehicleId)
        {
            var updated = await mediaAdminService.SetPrimaryAsync(id);

            if (!updated)
            {
                TempData["Error"] = "Le média principal n'a pas pu être mis à jour.";
            }

            return RedirectToAction(
                nameof(Index),
                new { selectedVehicleId }
            );
        }
    }
}