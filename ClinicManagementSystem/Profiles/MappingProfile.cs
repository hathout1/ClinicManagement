using AutoMapper;
using ClinicManagementSystem.DTOs.Clinics;
using ClinicManagementSystem.DTOs.Doctors;
using ClinicManagementSystem.Entities;
using ClinicManagementSystem.Entities.Enums;

namespace ClinicManagementSystem.Profiles
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            MapClinic();
            MapDoctor();
        }

        private void MapClinic()
        {
            CreateMap<Clinic, ClinicDto>();
            CreateMap<CreateClinicDto, Clinic>();
            CreateMap<UpdateClinicDto, Clinic>();
        }
        private void MapDoctor()
        {
            CreateMap<Doctor, DoctorDto>()
                .ForMember(dest => dest.Title, options => options.MapFrom(src => src.Title.ToString()))
                .ForMember(dest => dest.ClinicName, options => options.MapFrom(src => src.Clinic.Name));
            CreateMap<CreateDoctorDto, Doctor>()
                .ForMember(dest => dest.Title, options => options.MapFrom(src => Enum.Parse<DoctorTitle>(src.Title, true)));
            CreateMap<UpdateDoctorDto, Doctor>()
                .ForMember(dest => dest.Title, options => options.MapFrom(src => Enum.Parse<DoctorTitle>(src.Title, true)));

        }
    }
}
