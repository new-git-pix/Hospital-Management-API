using System.ComponentModel.DataAnnotations;

namespace HospitalManagementAPI.Models
{
    public class Appointment
    {
        public int Id { get; set; }

        [Required]
        public int PatientId { get; set; }
        public Patient? Patient { get; set; }

        [Required]
        public int DoctorId { get; set; }
        public Doctor? Doctor { get; set; }

        [Required]
        public DateTime AppointmentDate { get; set; }

        public string TimeSlot { get; set; }

        public string Status { get; set; } = "Scheduled";
        // Scheduled, Completed, Cancelled, Rescheduled

        public string? Reason { get; set; }

        public string? Notes { get; set; }

        public DateTime CreatedOn { get; set; } = DateTime.Now;
    }
}