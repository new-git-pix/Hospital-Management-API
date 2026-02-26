using System.ComponentModel.DataAnnotations;

namespace HospitalManagementAPI.DTOs
{
    public class RegisterDto
    {
        [Required]
        public string FullName { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        [MinLength(6)]
        public string Password { get; set; }

        public string Role { get; set; } = "Patient";
        // Admin, Doctor, Patient
    }
}