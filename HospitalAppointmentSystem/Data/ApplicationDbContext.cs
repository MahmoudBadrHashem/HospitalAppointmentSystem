using HospitalAppointmentSystem.Models;
using Microsoft.EntityFrameworkCore;

namespace HospitalAppointmentSystem.Data
{
    public class ApplicationDbContext : DbContext
    {
        
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options) { }

        public DbSet<Doctor> Doctors { get; set; }
        public DbSet<Patient> Patients { get; set; }
        public DbSet<Appointment> Appointments { get; set; }

        public DbSet<AppointmentRecord> AppointmentRecords { get; set; }

        

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Doctor>().HasData(
                new Doctor { Id = 1, Name = "Dr. Ahmed Ali", Image = "doctor1.jpg", Specialization = "Cardiology" },
                new Doctor { Id = 2, Name = "Dr. Sara Mohamed", Image = "doctor2.jpg", Specialization = "Dermatology" },
                new Doctor { Id = 3, Name = "Dr. Mostafa Hassan", Image = "doctor3.jpg", Specialization = "Neurology" },
                new Doctor { Id = 4, Name = "Dr. Mahmoud Badr", Image = "doctor4.jpg", Specialization = "Internal Medicine" },
                new Doctor { Id = 5, Name = "Dr. Mohamed Euoon", Image = "doctor5.jpg", Specialization = "Ophthalmology" },
                new Doctor { Id = 6, Name = "Dr. Mahmoud Aziz", Image = "doctor6.jpg", Specialization = "Radiology" }
            );
        }
    }
}