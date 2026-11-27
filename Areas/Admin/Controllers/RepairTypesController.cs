using ExpressVoiture.Interfaces;
using ExpressVoiture.Models.ViewModels.Admin;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ExpressVoiture.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize]
    public class RepairTypesController(
        IRepairTypeAdminService repairTypeAdminService)
        : Controller
    {
        [HttpGet]
        public async Task<IActionResult> Index(int? editId)
        {
            var model =
                await repairTypeAdminService
                    .GetIndexModelAsync(editId);

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            RepairTypeFormViewModel model)
        {
            if (!ModelState.IsValid)
            {
                var page =
                    await repairTypeAdminService
                        .GetIndexModelAsync();

                page.CreateModel = model;

                return View("Index", page);
            }

            var created =
                await repairTypeAdminService.CreateAsync(model);

            if (!created)
            {
                ModelState.AddModelError(
                    nameof(model.Name),
                    "Ce type de réparation existe déjà.");

                var page =
                    await repairTypeAdminService
                        .GetIndexModelAsync();

                page.CreateModel = model;

                return View("Index", page);
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            RepairTypeFormViewModel model)
        {
            if (!ModelState.IsValid)
            {
                var page =
                    await repairTypeAdminService
                        .GetIndexModelAsync();

                page.EditModel = model;

                return View("Index", page);
            }

            var updated =
                await repairTypeAdminService.UpdateAsync(model);

            if (!updated)
            {
                ModelState.AddModelError(
                    nameof(model.Name),
                    "Ce type existe déjà ou est introuvable.");

                var page =
                    await repairTypeAdminService
                        .GetIndexModelAsync();

                page.EditModel = model;

                return View("Index", page);
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted =
                await repairTypeAdminService.DeleteAsync(id);

            if (!deleted)
            {
                TempData["Error"] =
                    "Ce type ne peut pas être supprimé car il est utilisé.";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}