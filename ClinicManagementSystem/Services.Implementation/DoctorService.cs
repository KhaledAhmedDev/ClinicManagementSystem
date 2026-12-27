using AutoMapper;
using ClinicManagementSystem.DTOs.DoctorDTOs;
using ClinicManagementSystem.Entities;
using ClinicManagementSystem.Repositories.Contract;
using ClinicManagementSystem.Services.Contract;

namespace ClinicManagementSystem.Services.Implementation
{
    public class DoctorService:IDoctorService
    {
        private readonly IDoctorRepository _doctorRepository;
     
        private readonly IMapper _mapper;

        public DoctorService(IDoctorRepository doctorRepository,
            IGenericRepository<Clinic> clinicRepository,
            IMapper mapper)
        {
            _doctorRepository = doctorRepository;
            _mapper = mapper;
        }
        public async Task<IEnumerable<DoctorDto>> GetAllAsync(CancellationToken ct = default)
        {
            var doctors = await _doctorRepository.GetAllWithClinicAsync(ct);
            return _mapper.Map<IEnumerable<DoctorDto>>(doctors);
        }
        public async Task<DoctorDto?> GetByIdAsync(int id, CancellationToken ct = default)
        {
            var doctor = await _doctorRepository.GetByIdWithClinicAsync(id, ct);
            if (doctor is null) return null;
            return _mapper.Map<DoctorDto>(doctor);
        }

        public async Task<DoctorDto> CreateAsync(CreateDoctorDto dto, CancellationToken ct = default)
        {
           

            var doctor = _mapper.Map<Doctor>(dto);
            await _doctorRepository.AddAsync(doctor, ct);

            return _mapper.Map<DoctorDto>(await _doctorRepository.GetByIdWithClinicAsync(doctor.Id, ct));
        }

        public async Task<bool> UpdateAsync(int id, UpdateDoctorDto dto, CancellationToken ct = default)
        {
            var doctor = await _doctorRepository.GetByIdAsync(id, ct);
            if (doctor is null) return false;

          

            _mapper.Map(dto, doctor);
           return await _doctorRepository.UpdateAsync(ct)>0;
        }

        public async Task<bool> DeleteAsync(int id, CancellationToken ct = default)
        {
            var doctor = await _doctorRepository.GetByIdAsync(id, ct);
            if (doctor is null) return false;

          return  await _doctorRepository.DeleteAsync(doctor, ct)>0;
            
        }


    }
}
