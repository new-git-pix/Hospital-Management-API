using System.ComponentModel.DataAnnotations;

namespace HospitalManagementAPI.Models
{
    public class MedicalRecord
    {
        public int Id { get; set; }

        [Required]
        public int PatientId { get; set; }
        public Patient? Patient { get; set; }

        [Required]
        public int DoctorId { get; set; }
        public Doctor? Doctor { get; set; }

        [Required]
        public string Diagnosis { get; set; }

        public string? Prescription { get; set; }

        public string? Notes { get; set; }

        public DateTime RecordDate { get; set; } = DateTime.Now;
    }
}