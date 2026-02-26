using System.ComponentModel.DataAnnotations;

namespace HospitalManagementAPI.DTOs
{
    public class PatientCreateDto
    {
        [Required]
        public string FullName { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        public string Phone { get; set; }

        public DateTime DateOfBirth { get; set; }
        public string Gender { get; set; }
        public string? Address { get; set; }
        public string? BloodGroup { get; set; }
    }

    public class PatientResponseDto
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public DateTime DateOfBirth { get; set; }
        public string Gender { get; set; }
        public string? Address { get; set; }
        public string? BloodGroup { get; set; }
        public DateTime RegisteredOn { get; set; }
        public int TotalAppointments { get; set; }
    }
}