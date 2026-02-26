using HospitalManagementAPI.Models;

namespace HospitalManagementAPI.Repositories
{
    public interface IMedicalRecordRepository
    {
        Task<IEnumerable<MedicalRecord>> GetAllAsync();
        Task<MedicalRecord?> GetByIdAsync(int id);
        Task<IEnumerable<MedicalRecord>> GetByPatientIdAsync(int patientId);
        Task<MedicalRecord> CreateAsync(MedicalRecord record);
        Task<MedicalRecord?> UpdateAsync(int id, MedicalRecord record);
    }
}