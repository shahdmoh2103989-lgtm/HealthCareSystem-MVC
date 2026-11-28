using HealthCare.BLL.Interfaces;
using HealthCare.DAL.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace HealthCare.PL.Controllers
{
    public class AppointmentsController : Controller
    {
        private const int PageSize = 10;

        private readonly IAppointmentService _appointmentService;
        private readonly IPatientService _patientService;
        private readonly IDoctorService _doctorService;

        public AppointmentsController(
            IAppointmentService appointmentService,
            IPatientService patientService,
            IDoctorService doctorService)
        {
            _appointmentService = appointmentService;
            _patientService = patientService;
            _doctorService = doctorService;
        }

        [HttpGet]
        public async Task<IActionResult> Index(int pageIndex = 1)
        {
            var result = await _appointmentService.GetAllAsync(
                pageIndex, PageSize);

            if (!result.Successeded || result.Data is null)
                return Problem(result.Error);

            return View(result.Data);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            await LoadPatientsAndDoctors();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Appointment appointment)
        {
            ModelState.Remove("Patient");
            ModelState.Remove("Doctor");

            if (!ModelState.IsValid)
            {
                await LoadPatientsAndDoctors();
                return View(appointment);
            }

            var result = await _appointmentService.CreateAsync(appointment);

            if (!result.Successeded)
            {
                ModelState.AddModelError(string.Empty, result.Error!);
                await LoadPatientsAndDoctors();
                return View(appointment);
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Details(int? id)
        {
            return await AppointmentControllerHandlerAsync(
                id, nameof(Details));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int? id)
        {
            if (!id.HasValue)
                return BadRequest();

            var result = await _appointmentService.GetByIdAsync(id.Value);

            if (!result.Successeded || result.Data is null)
                return NotFound();

            await LoadPatientsAndDoctors();

            return View(result.Data);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Appointment appointment)
        {
            if (id != appointment.Id)
                return BadRequest();

            ModelState.Remove("Patient");
            ModelState.Remove("Doctor");

            if (!ModelState.IsValid)
            {
                await LoadPatientsAndDoctors();
                return View(appointment);
            }

            var result = await _appointmentService.UpdateAsync(appointment);

            if (!result.Successeded)
            {
                ModelState.AddModelError(string.Empty, result.Error!);
                await LoadPatientsAndDoctors();
                return View(appointment);
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int? id)
        {
            return await AppointmentControllerHandlerAsync(
                id, nameof(Delete));
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var result = await _appointmentService.DeleteAsync(id);

            if (!result.Successeded)
                return NotFound();

            return RedirectToAction(nameof(Index));
        }
        private async Task<IActionResult> AppointmentControllerHandlerAsync(
            int? id, string viewName)
        {
            if (!id.HasValue)
                return BadRequest();

            var result = await _appointmentService.GetByIdAsync(id.Value);

            if (!result.Successeded || result.Data is null)
                return NotFound();

            return View(viewName, result.Data);
        }

        private async Task LoadPatientsAndDoctors()
        {
            var patientsResult = await _patientService.GetAllAsync(
                null, 1, int.MaxValue);

            var doctorsResult = await _doctorService.GetAllAsync(
                1, int.MaxValue);

            ViewBag.Patients = new SelectList(
                patientsResult.Data ?? Enumerable.Empty<Patient>(),
                "Id", "FullName");

            ViewBag.Doctors = new SelectList(
                doctorsResult.Data ?? Enumerable.Empty<Doctor>(),
                "Id", "FullName");
        }
    }
}