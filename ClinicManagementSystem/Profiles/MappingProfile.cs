using AutoMapper;
using ClinicManagementSystem.DTOs.ClinicDTOs;
using ClinicManagementSystem.DTOs.DoctorDTOs;
using ClinicManagementSystem.DTOs.PatientDTOs;
using ClinicManagementSystem.Entities;

namespace ClinicManagementSystem.Profiles
{
    public class MappingProfile:Profile
    {

        public MappingProfile()
        {
            MapClinic();
            MapDoctors();
            MapPatient();
        }


        private void MapClinic()
        {
            CreateMap<CreateClinicDto, Clinic>();
            CreateMap<UpdateClinicDto, Clinic>();

            CreateMap<Clinic, ClinicDto>();
        }

        private void MapDoctors()
        {
            CreateMap<Doctor, DoctorDto>();
            CreateMap<CreateDoctorDto, Doctor>();
            CreateMap<UpdateDoctorDto, Doctor>();
        }

        private void MapPatient()
        {
            CreateMap<Patient, PatientDto>();
            CreateMap<CreatePatientDto, Patient>();
            CreateMap<UpdatePatientDto, Patient>();
        }

    }
}
