namespace HospitalAppointmentSystem.Models
{
    public class AppointmentRecord
    {
        public int Id { get; set; }
        public string PatientName { get; set; }
        public string DoctorName { get; set; }
        public string Specialization { get; set; }
        public DateTime Date { get; set; }
        public TimeSpan Time { get; set; }
        public DateTime BookedAt { get; set; } = DateTime.Now;
    }
}