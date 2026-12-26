using AutoMapper;
using ClinicManagementSystem.DTOs.ClinicDTOs;
using ClinicManagementSystem.Entities;

namespace ClinicManagementSystem.Profiles
{
    public class MappingProfile:Profile
    {

        public MappingProfile()
        {
            MapClinic();
        }


        private void MapClinic()
        {
            CreateMap<CreateClinicDto, Clinic>();
            CreateMap<UpdateClinicDto, Clinic>();

            CreateMap<Clinic, ClinicDto>();
        }


    }
}
