using System.ComponentModel.DataAnnotations;

namespace HospitalManagementAPI.Models
{
    public class Doctor
    {
        public int Id { get; set; }

        [Required]
        public string FullName { get; set; }

        [Required]
        public string Specialization { get; set; }

        [Required]
        public string Email { get; set; }

        public string Phone { get; set; }

        public string? Qualification { get; set; }

        public int ExperienceYears { get; set; }

        public bool IsAvailable { get; set; } = true;

        public ICollection<Appointment>? Appointments { get; set; }
        public ICollection<MedicalRecord>? MedicalRecords { get; set; }
    }
}