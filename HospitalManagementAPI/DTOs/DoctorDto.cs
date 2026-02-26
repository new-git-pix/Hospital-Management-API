using System.ComponentModel.DataAnnotations;

namespace HospitalManagementAPI.DTOs
{
    public class DoctorCreateDto
    {
        [Required]
        public string FullName { get; set; }

        [Required]
        public string Specialization { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }

        public string Phone { get; set; }
        public string? Qualification { get; set; }
        public int ExperienceYears { get; set; }
    }

    public class DoctorResponseDto
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public string Specialization { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string? Qualification { get; set; }
        public int ExperienceYears { get; set; }
        public bool IsAvailable { get; set; }
    }
}