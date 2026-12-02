using AutoMapper;
using HealthCare.BLL.Interfaces;
using HealthCare.DAL.Models;
using HealthCare.PL.Utilities;
using HealthCare.PL.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace HealthCare.PL.Controllers
{
    public class PatientsController : Controller
    {
        private const int PageSize = 10;

        private readonly IPatientService _patientService;
        private readonly IMapper _mapper;

        public PatientsController(
            IPatientService patientService,
            IMapper mapper)
        {
            _patientService = patientService;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<IActionResult> Index(
            string? searchValue, int pageIndex = 1)
        {
            var result = await _patientService.GetAllAsync(
                searchValue, pageIndex, PageSize);

            if (!result.Successeded || result.Data is null)
                return Problem(result.Error);

            ViewBag.SearchValue = searchValue;

            return View(result.Data);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View(new PatientViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            PatientViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var patient = _mapper.Map<Patient>(model);

            if (model.Image is not null)
            {
                patient.ImageName = DocumentSettings.UploadFile(
                    model.Image, "Patients");
            }

            var result = await _patientService.CreateAsync(patient);

            if (!result.Successeded)
            {
                ModelState.AddModelError(string.Empty, result.Error!);
                return View(model);
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Details(int? id)
        {
            if (!id.HasValue)
                return BadRequest();

            var result = await _patientService.GetByIdAsync(id.Value);

            if (!result.Successeded || result.Data is null)
                return NotFound();

            var model = _mapper.Map<PatientViewModel>(result.Data);

            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int? id)
        {
            if (!id.HasValue)
                return BadRequest();

            var result = await _patientService.GetByIdAsync(id.Value);

            if (!result.Successeded || result.Data is null)
                return NotFound();

            var model = _mapper.Map<PatientViewModel>(result.Data);

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id, PatientViewModel model)
        {
            if (id != model.Id)
                return BadRequest();

            if (!ModelState.IsValid)
                return View(model);

            var patientResult = await _patientService.GetByIdAsync(id);

            if (!patientResult.Successeded ||
                patientResult.Data is null)
                return NotFound();

            var patient = patientResult.Data;

            _mapper.Map(model, patient);

            if (model.Image is not null)
            {
                if (!string.IsNullOrEmpty(patient.ImageName))
                {
                    DocumentSettings.DeleteFile(
                        patient.ImageName, "Patients");
                }

                patient.ImageName = DocumentSettings.UploadFile(
                    model.Image, "Patients");
            }

            var result = await _patientService.UpdateAsync(patient);

            if (!result.Successeded)
            {
                ModelState.AddModelError(string.Empty, result.Error!);
                return View(model);
            }

            return RedirectToAction(nameof(Index));
        }
        [HttpGet]
        public async Task<IActionResult> Delete(int? id)
        {
            if (!id.HasValue)
                return BadRequest();

            var result = await _patientService.GetByIdAsync(id.Value);

            if (!result.Successeded || result.Data is null)
                return NotFound();

            var model = _mapper.Map<PatientViewModel>(result.Data);

            return View(model);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int? id)
        {
            if (!id.HasValue)
                return BadRequest();

            var patientResult = await _patientService.GetByIdAsync(id.Value);

            if (!patientResult.Successeded ||
                patientResult.Data is null)
                return NotFound();

            var patient = patientResult.Data;

            var result = await _patientService.DeleteAsync(id.Value);

            if (!result.Successeded)
                return NotFound();

            try
            {
                if (!string.IsNullOrEmpty(patient.ImageName))
                {
                    DocumentSettings.DeleteFile(
                        patient.ImageName, "Patients");
                }

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                return Problem(ex.Message);
            }
        }
    }
}