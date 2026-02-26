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
    public class AppointmentsController : ControllerBase
    {
        private readonly IAppointmentRepository _repository;

        public AppointmentsController(IAppointmentRepository repository)
        {
            _repository = repository;
        }

        [HttpGet]
        [Authorize(Roles = "Admin,Doctor")]
        public async Task<IActionResult> GetAll()
        {
            var appointments = await _repository.GetAllAsync();
            var result = appointments.Select(a => new AppointmentResponseDto
            {
                Id = a.Id,
                PatientName = a.Patient?.FullName,
                DoctorName = a.Doctor?.FullName,
                DoctorSpecialization = a.Doctor?.Specialization,
                AppointmentDate = a.AppointmentDate,
                TimeSlot = a.TimeSlot,
                Status = a.Status,
                Reason = a.Reason,
                Notes = a.Notes
            });
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var appointment = await _repository.GetByIdAsync(id);
            if (appointment == null) return NotFound("Appointment not found.");

            return Ok(new AppointmentResponseDto
            {
                Id = appointment.Id,
                PatientName = appointment.Patient?.FullName,
                DoctorName = appointment.Doctor?.FullName,
                DoctorSpecialization = appointment.Doctor?.Specialization,
                AppointmentDate = appointment.AppointmentDate,
                TimeSlot = appointment.TimeSlot,
                Status = appointment.Status,
                Reason = appointment.Reason,
                Notes = appointment.Notes
            });
        }

        [HttpPost]
        [Authorize(Roles = "Admin,Patient")]
        public async Task<IActionResult> Create(AppointmentCreateDto dto)
        {
            var appointment = new Appointment
            {
                PatientId = dto.PatientId,
                DoctorId = dto.DoctorId,
                AppointmentDate = dto.AppointmentDate,
                TimeSlot = dto.TimeSlot,
                Reason = dto.Reason,
                Status = "Scheduled"
            };

            var created = await _repository.CreateAsync(appointment);
            return CreatedAtAction(nameof(GetById),
                new { id = created.Id }, created);
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin,Doctor")]
        public async Task<IActionResult> Update(int id, AppointmentUpdateDto dto)
        {
            var appointment = new Appointment
            {
                AppointmentDate = dto.AppointmentDate,
                TimeSlot = dto.TimeSlot,
                Status = dto.Status,
                Notes = dto.Notes
            };

            var updated = await _repository.UpdateAsync(id, appointment);
            if (updated == null) return NotFound("Appointment not found.");

            return Ok(updated);
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin,Patient")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _repository.DeleteAsync(id);
            if (!result) return NotFound("Appointment not found.");

            return Ok(new { message = "Appointment cancelled successfully!" });
        }
    }
}