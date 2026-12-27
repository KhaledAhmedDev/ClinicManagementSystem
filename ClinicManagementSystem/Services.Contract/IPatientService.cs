using ClinicManagementSystem.DTOs.PatientDTOs;

namespace ClinicManagementSystem.Services.Contract
{
    public interface IPatientService
    {
        Task<IEnumerable<PatientDto>> GetAllPatientsAsync(CancellationToken ct = default);

        Task<PatientDto?> GetPatientByIdAsync(int id, CancellationToken ct = default);

        Task<PatientDto> CreatePatientAsync(CreatePatientDto dto, CancellationToken ct = default);

        Task<bool> UpdatePatientAsync(int id, UpdatePatientDto dto, CancellationToken ct = default);

        Task<bool> DeletePatientAsync(int id, CancellationToken ct = default);
    }
}
