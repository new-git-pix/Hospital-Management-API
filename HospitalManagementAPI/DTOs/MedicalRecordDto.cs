using System.ComponentModel.DataAnnotations;

namespace HospitalManagementAPI.DTOs
{
    public class MedicalRecordCreateDto
    {
        [Required]
        public int PatientId { get; set; }

        [Required]
        public int DoctorId { get; set; }

        [Required]
        public string Diagnosis { get; set; }

        public string? Prescription { get; set; }
        public string? Notes { get; set; }
    }

    public class MedicalRecordResponseDto
    {
        public int Id { get; set; }
        public string PatientName { get; set; }
        public string DoctorName { get; set; }
        public string Diagnosis { get; set; }
        public string? Prescription { get; set; }
        public string? Notes { get; set; }
        public DateTime RecordDate { get; set; }
    }
}