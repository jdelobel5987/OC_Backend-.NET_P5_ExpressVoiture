using ExpressVoiture.Interfaces;
using ExpressVoiture.Models.ViewModels.Admin;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ExpressVoiture.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize]
    public class ModelsController(
        IModelAdminService modelAdminService
    ) : Controller
    {
        [HttpGet]
        public async Task<IActionResult> Index(int? editId)
        {
            var model = await modelAdminService.GetIndexModelAsync(editId);

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ModelFormViewModel model)
        {
            if (!ModelState.IsValid)
            {
                var page = await modelAdminService.GetIndexModelAsync();

                model.BrandOptions = page.CreateModel.BrandOptions;

                page.CreateModel = model;

                return View("Index", page);
            }

            var modelId = await modelAdminService.CreateAsync(model);

            if (modelId is null)
            {
                ModelState.AddModelError(
                    nameof(model.Name),
                    "Ce modèle existe déjà pour cette marque."
                );

                var page = await modelAdminService.GetIndexModelAsync();

                model.BrandOptions = page.CreateModel.BrandOptions;

                page.CreateModel = model;

                return View("Index", page);
            }

            return RedirectToAction(nameof(Index));
        }

        // creation depuis le formulaire d'ajout d'un véhicule
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateFromVehicle(
            ModelFormViewModel model)
        {
            if (!ModelState.IsValid)
                return ValidationProblem(ModelState);

            var modelId = await modelAdminService.CreateAsync(model);

            if (modelId is null)
                return Conflict(new
                {
                    message = "Ce modèle existe déjà pour cette marque."
                });

            return Ok(new
            {
                id = modelId.Value,
                name = model.Name.Trim(),
                brandId = model.BrandId
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(ModelFormViewModel model)
        {
            if (!ModelState.IsValid)
            {
                var page = await modelAdminService.GetIndexModelAsync();

                model.BrandOptions = page.CreateModel.BrandOptions;

                page.EditModel = model;

                return View("Index", page);
            }

            var updated = await modelAdminService.UpdateAsync(model);

            if (!updated)
            {
                ModelState.AddModelError(
                    nameof(model.Name),
                    "Ce modèle existe déjà pour cette marque."
                );

                var page = await modelAdminService.GetIndexModelAsync();

                model.BrandOptions = page.CreateModel.BrandOptions;

                page.EditModel = model;

                return View("Index", page);
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await modelAdminService.DeleteAsync(id);

            if (!deleted)
            {
                TempData["Error"] = "Ce modèle ne peut pas être supprimé car il est utilisé.";
            }

            return RedirectToAction(nameof(Index));
        }

    }
}
