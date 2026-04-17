using Microsoft.AspNetCore.Mvc;
using HospitalAppointmentSystem.Data;
using HospitalAppointmentSystem.Models;

namespace HospitalAppointmentSystem.Controllers
{
    public class AppointmentsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AppointmentsController(ApplicationDbContext context)
        {
            _context = context;
        }

        
        public IActionResult Book(int doctorId)
        {
            var doctor = _context.Doctors.FirstOrDefault(d => d.Id == doctorId);
            if (doctor == null) return NotFound();
            ViewBag.Doctor = doctor;
            return View();
        }

        
        [HttpPost]
        public IActionResult Book(Appointment model, string patientName)
        {
            var doctor = _context.Doctors.FirstOrDefault(d => d.Id == model.DoctorId);

            if (string.IsNullOrWhiteSpace(patientName))
                TempData["Error"] = "Patient name is required.";
            else if (!patientName.All(c => char.IsLetter(c) || c == ' '))
                TempData["Error"] = "Patient name must contain letters only.";
            else if (model.Date.Date < DateTime.Today)
                TempData["Error"] = "Please select a future date.";
            else if (model.Date.DayOfWeek == DayOfWeek.Friday || model.Date.DayOfWeek == DayOfWeek.Saturday)
                TempData["Error"] = "Appointments are only available Sunday to Thursday.";
            else if (model.Time == default)
                TempData["Error"] = "Please select a valid time.";
            else if (_context.Appointments.Any(a =>
                a.DoctorId == model.DoctorId &&
                a.Date.Date == model.Date.Date &&
                a.Time == model.Time))
                TempData["Error"] = "This time slot is already booked.";
            else if (_context.AppointmentRecords.Any(a =>
                a.PatientName.ToLower() == patientName.ToLower().Trim() &&
                a.DoctorName == doctor.Name &&
                a.Date.Date == model.Date.Date))
                TempData["Error"] = "This patient already has an appointment with this doctor on the same day.";
            else
            {
                var patient = new Patient { Name = patientName.Trim() };
                _context.Patients.Add(patient);
                _context.SaveChanges();

                model.PatientId = patient.Id;
                _context.Appointments.Add(model);
                _context.SaveChanges();

                var record = new AppointmentRecord
                {
                    PatientName = patientName.Trim(),
                    DoctorName = doctor.Name,
                    Specialization = doctor.Specialization,
                    Date = model.Date,
                    Time = model.Time,
                    BookedAt = DateTime.Now
                };
                _context.AppointmentRecords.Add(record);
                _context.SaveChanges();

                TempData["Success"] = "Appointment booked successfully!";
            }

            return RedirectToAction("Book", new { doctorId = model.DoctorId });
        }

        
        public IActionResult Records()
        {
            var records = _context.AppointmentRecords
                .OrderByDescending(r => r.Date)
                .ThenBy(r => r.Time)
                .ToList();
            return View(records);
        }

        
        [HttpPost]
        public IActionResult Delete(int id)
        {
            var record = _context.AppointmentRecords.Find(id);
            if (record != null)
            {
                _context.AppointmentRecords.Remove(record);
                _context.SaveChanges();
            }
            return RedirectToAction("Records");


        }


        public IActionResult GetAvailableTimes(int doctorId, DateTime date)
        {
            if (doctorId == 0 || date == default)
                return Json(new List<string>());

           
            var bookedTimes = _context.Appointments
                .Where(a => a.DoctorId == doctorId && a.Date.Date == date.Date)
                .Select(a => a.Time)
                .ToList();

            
            var allTimes = new List<TimeSpan>();

            var start = new TimeSpan(8, 0, 0);   
            var end = new TimeSpan(17, 0, 0);    

            while (start <= end)
            {
                allTimes.Add(start);
                start = start.Add(TimeSpan.FromMinutes(30));
            }

          
            var availableTimes = allTimes
                .Where(t => !bookedTimes.Contains(t))
                .Select(t => t.ToString(@"hh\:mm"))
                .ToList();

            return Json(availableTimes);
        }
    }
}