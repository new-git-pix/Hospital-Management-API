using HospitalManagementAPI.DTOs;
using HospitalManagementAPI.Models;
using HospitalManagementAPI.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HospitalManagementAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class DoctorsController : ControllerBase
    {
        private readonly IDoctorRepository _repository;

        public DoctorsController(IDoctorRepository repository)
        {
            _repository = repository;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var doctors = await _repository.GetAllAsync();
            var result = doctors.Select(d => new DoctorResponseDto
            {
                Id = d.Id,
                FullName = d.FullName,
                Specialization = d.Specialization,
                Email = d.Email,
                Phone = d.Phone,
                Qualification = d.Qualification,
                ExperienceYears = d.ExperienceYears,
                IsAvailable = d.IsAvailable
            });
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var doctor = await _repository.GetByIdAsync(id);
            if (doctor == null) return NotFound("Doctor not found.");

            return Ok(new DoctorResponseDto
            {
                Id = doctor.Id,
                FullName = doctor.FullName,
                Specialization = doctor.Specialization,
                Email = doctor.Email,
                Phone = doctor.Phone,
                Qualification = doctor.Qualification,
                ExperienceYears = doctor.ExperienceYears,
                IsAvailable = doctor.IsAvailable
            });
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create(DoctorCreateDto dto)
        {
            var doctor = new Doctor
            {
                FullName = dto.FullName,
                Specialization = dto.Specialization,
                Email = dto.Email,
                Phone = dto.Phone,
                Qualification = dto.Qualification,
                ExperienceYears = dto.ExperienceYears
            };

            var created = await _repository.CreateAsync(doctor);
            return CreatedAtAction(nameof(GetById),
                new { id = created.Id }, created);
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Update(int id, DoctorCreateDto dto)
        {
            var doctor = new Doctor
            {
                FullName = dto.FullName,
                Specialization = dto.Specialization,
                Email = dto.Email,
                Phone = dto.Phone,
                Qualification = dto.Qualification,
                ExperienceYears = dto.ExperienceYears
            };

            var updated = await _repository.UpdateAsync(id, doctor);
            if (updated == null) return NotFound("Doctor not found.");

            return Ok(updated);
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _repository.DeleteAsync(id);
            if (!result) return NotFound("Doctor not found.");

            return Ok(new { message = "Doctor deleted successfully!" });
        }
    }
}