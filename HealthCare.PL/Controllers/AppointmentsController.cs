using HealthCare.BLL.Interfaces;
using HealthCare.DAL.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace HealthCare.PL.Controllers
{
    public class AppointmentsController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;

        public AppointmentsController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        // GET: Appointments
        public async Task<IActionResult> Index()
        {
            var appointments = await _unitOfWork.Appointments.GetAllAsync();
            return View(appointments);
        }

        // GET: Appointments/Create
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            await LoadPatientsAndDoctors();
            return View();
        }

        // POST: Appointments/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Appointment appointment)
        {
            ModelState.Remove("Patient");
            ModelState.Remove("Doctor");

            if (ModelState.IsValid)
            {
                Console.WriteLine("ModelState is Valid");

                await _unitOfWork.Appointments.CreateAsync(appointment);
                await _unitOfWork.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }

            Console.WriteLine("ModelState is Invalid");

            foreach (var error in ModelState.Values.SelectMany(v => v.Errors))
            {
                Console.WriteLine(error.ErrorMessage);
            }

            await LoadPatientsAndDoctors();
            return View(appointment);
        }

        // GET: Appointments/Edit/5
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var appointment = await _unitOfWork.Appointments.GetAsync(id);

            if (appointment == null)
            {
                return NotFound();
            }

            await LoadPatientsAndDoctors();
            return View(appointment);
        }

        // POST: Appointments/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Appointment appointment)
        {
            if (id != appointment.Id)
            {
                return NotFound();
            }

            ModelState.Remove("Patient");
            ModelState.Remove("Doctor");

            if (ModelState.IsValid)
            {
                _unitOfWork.Appointments.Update(appointment);
                await _unitOfWork.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }

            await LoadPatientsAndDoctors();
            return View(appointment);
        }

        // GET: Appointments/Delete/5
        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var appointment = await _unitOfWork.Appointments.GetAsync(id);

            if (appointment == null)
            {
                return NotFound();
            }

            return View(appointment);
        }

        // POST: Appointments/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var appointment = await _unitOfWork.Appointments.GetAsync(id);

            if (appointment == null)
            {
                return NotFound();
            }

            _unitOfWork.Appointments.Delete(appointment);
            await _unitOfWork.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        // Load Patients and Doctors
        private async Task LoadPatientsAndDoctors()
        {
            var patients = await _unitOfWork.Patients.GetAllAsync();
            var doctors = await _unitOfWork.Doctors.GetAllAsync();

            ViewBag.Patients = new SelectList(patients, "Id", "FullName");
            ViewBag.Doctors = new SelectList(doctors, "Id", "FullName");
        }
    }
}