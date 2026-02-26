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
    public class MedicalRecordsController : ControllerBase
    {
        private readonly IMedicalRecordRepository _repository;

        public MedicalRecordsController(IMedicalRecordRepository repository)
        {
            _repository = repository;
        }

        [HttpGet]
        [Authorize(Roles = "Admin,Doctor")]
        public async Task<IActionResult> GetAll()
        {
            var records = await _repository.GetAllAsync();
            var result = records.Select(m => new MedicalRecordResponseDto
            {
                Id = m.Id,
                PatientName = m.Patient?.FullName,
                DoctorName = m.Doctor?.FullName,
                Diagnosis = m.Diagnosis,
                Prescription = m.Prescription,
                Notes = m.Notes,
                RecordDate = m.RecordDate
            });
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var record = await _repository.GetByIdAsync(id);
            if (record == null) return NotFound("Medical record not found.");

            return Ok(new MedicalRecordResponseDto
            {
                Id = record.Id,
                PatientName = record.Patient?.FullName,
                DoctorName = record.Doctor?.FullName,
                Diagnosis = record.Diagnosis,
                Prescription = record.Prescription,
                Notes = record.Notes,
                RecordDate = record.RecordDate
            });
        }

        [HttpGet("patient/{patientId}")]
        public async Task<IActionResult> GetByPatient(int patientId)
        {
            var records = await _repository.GetByPatientIdAsync(patientId);
            var result = records.Select(m => new MedicalRecordResponseDto
            {
                Id = m.Id,
                PatientName = m.Patient?.FullName,
                DoctorName = m.Doctor?.FullName,
                Diagnosis = m.Diagnosis,
                Prescription = m.Prescription,
                Notes = m.Notes,
                RecordDate = m.RecordDate
            });
            return Ok(result);
        }

        [HttpPost]
        [Authorize(Roles = "Admin,Doctor")]
        public async Task<IActionResult> Create(MedicalRecordCreateDto dto)
        {
            var record = new MedicalRecord
            {
                PatientId = dto.PatientId,
                DoctorId = dto.DoctorId,
                Diagnosis = dto.Diagnosis,
                Prescription = dto.Prescription,
                Notes = dto.Notes
            };

            var created = await _repository.CreateAsync(record);
            return CreatedAtAction(nameof(GetById),
                new { id = created.Id }, created);
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin,Doctor")]
        public async Task<IActionResult> Update(int id, MedicalRecordCreateDto dto)
        {
            var record = new MedicalRecord
            {
                Diagnosis = dto.Diagnosis,
                Prescription = dto.Prescription,
                Notes = dto.Notes
            };

            var updated = await _repository.UpdateAsync(id, record);
            if (updated == null) return NotFound("Medical record not found.");

            return Ok(updated);
        }
    }
}