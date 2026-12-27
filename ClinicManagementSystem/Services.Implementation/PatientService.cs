using AutoMapper;
using ClinicManagementSystem.DTOs.PatientDTOs;
using ClinicManagementSystem.Entities;
using ClinicManagementSystem.Exceptions;
using ClinicManagementSystem.Repositories.Contract;
using ClinicManagementSystem.Services.Contract;

namespace ClinicManagementSystem.Services.Implementation
{
    public class PatientService : IPatientService
    {
        private readonly IGenericRepository<Patient> _patientRepository;
        private readonly IMapper _mapper;

        public PatientService(IGenericRepository<Patient> patientRepository,IMapper mapper)
        {
            _patientRepository = patientRepository;
           _mapper = mapper;
        }
        public async Task<PatientDto> CreatePatientAsync(CreatePatientDto dto, CancellationToken ct = default)
        {
            //Business Validation
            if (await _patientRepository.AnyAsync(p => p.Phone == dto.Phone, ct))
                throw new ConflictException($"A patient with Phone:{dto.Phone} is already exists");

            var patient = _mapper.Map< Patient>(dto);  // detached
            await _patientRepository.AddAsync(patient);

            return _mapper.Map< PatientDto>(patient);
        }

        public async Task<bool> DeletePatientAsync(int id, CancellationToken ct = default)
        {
            var patient = await _patientRepository.GetByIdAsync(id, ct); //UnModified
            if (patient is null)
                return false;
            return await _patientRepository.DeleteAsync(patient, ct) > 0;
        }

        public async Task<IEnumerable<PatientDto>> GetAllPatientsAsync(CancellationToken ct = default)
        {
            var patients = await _patientRepository.GetAllAsync(ct);
            return _mapper.Map< IEnumerable<PatientDto>>(patients);
        }

        public async Task<PatientDto?> GetPatientByIdAsync(int id, CancellationToken ct = default)
        {
            var patient = await _patientRepository.GetByIdAsync(id, ct);
            if (patient is null)
                return null;

            return _mapper.Map< PatientDto>(patient);
        }

        public async Task<bool> UpdatePatientAsync(int id, UpdatePatientDto dto, CancellationToken ct = default)
        {
            var patient = await _patientRepository.GetByIdAsync(id, ct); //Unmodified

            if (patient is null)
                return false;

            if (await _patientRepository.AnyAsync(p => p.Phone == dto.Phone && p.Id != id))
                throw new ConflictException($"Cannot Update On Patient with existed Phone to another patient:{dto.Phone}");

            _mapper.Map(dto, patient);   //Modified

            return await _patientRepository.UpdateAsync(ct) > 0;
                

        }
    }
}
