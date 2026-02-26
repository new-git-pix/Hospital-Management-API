using System.ComponentModel.DataAnnotations;

namespace HospitalManagementAPI.Models
{
    public class Patient
    {
        public int Id { get; set; }

        [Required]
        public string FullName { get; set; }

        [Required]
        public string Email { get; set; }

        [Required]
        public string Phone { get; set; }

        public DateTime DateOfBirth { get; set; }

        public string Gender { get; set; }

        public string? Address { get; set; }

        public string? BloodGroup { get; set; }

        public DateTime RegisteredOn { get; set; } = DateTime.Now;

        public ICollection<Appointment>? Appointments { get; set; }
        public ICollection<MedicalRecord>? MedicalRecords { get; set; }
    }
}