using HealthCare.BLL.Interfaces;
using HealthCare.DAL.Models;
using Microsoft.AspNetCore.Mvc;

namespace HealthCare.PL.Controllers
{
    public class PatientsController : Controller
    {
        private const int PageSize = 10;

        private readonly IPatientService _patientService;

        public PatientsController(IPatientService patientService)
        {
            _patientService = patientService;
        }

        [HttpGet]
        public async Task<IActionResult> Index(int pageIndex = 1)
        {
            var result = await _patientService.GetAllAsync(
                pageIndex, PageSize);

            if (!result.Successeded || result.Data is null)
                return Problem(result.Error);

            return View(result.Data);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Patient patient)
        {
            if (!ModelState.IsValid)
                return View(patient);

            var result = await _patientService.CreateAsync(patient);

            if (!result.Successeded)
            {
                ModelState.AddModelError(string.Empty, result.Error!);
                return View(patient);
            }

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Details(int? id)
            => await PatientControllerHandlerAsync(id, nameof(Details));

        [HttpGet]
        public async Task<IActionResult> Edit(int? id)
            => await PatientControllerHandlerAsync(id, nameof(Edit));

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Patient patient)
        {
            if (id != patient.Id)
                return BadRequest();

            if (!ModelState.IsValid)
                return View(patient);

            var result = await _patientService.UpdateAsync(patient);

            if (!result.Successeded)
            {
                ModelState.AddModelError(string.Empty, result.Error!);
                return View(patient);
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int? id)
            => await PatientControllerHandlerAsync(id, nameof(Delete));

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var result = await _patientService.DeleteAsync(id);

            if (!result.Successeded)
                return NotFound();

            return RedirectToAction(nameof(Index));
        }

        private async Task<IActionResult> PatientControllerHandlerAsync(
            int? id, string viewName)
        {
            if (!id.HasValue)
                return BadRequest();

            var result = await _patientService.GetByIdAsync(id.Value);

            if (!result.Successeded || result.Data is null)
                return NotFound();

            return View(viewName, result.Data);
        }
    }
}