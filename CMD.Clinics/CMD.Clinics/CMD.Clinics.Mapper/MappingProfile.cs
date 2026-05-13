using AutoMapper;
using CMD.Clinics.API.DTOs;
using CMD.Clinics.API.DTOs.Clinics;
using CMD.Clinics.Repositories.Models.Clinics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMD.Clinics.Mapper
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // Mapping between ClinicDto and ClinicModel
            // This configuration specifies how to map from ClinicDto to ClinicModel for various properties
            CreateMap<ClinicDto, ClinicModel>()
                // Mapping Address property from ClinicDto to ClinicModel
                .ForMember(dest => dest.Address, opt => opt.MapFrom(src => src.Address))
                // Mapping Contact property from ClinicDto to ClinicModel
                .ForMember(dest => dest.Contact, opt => opt.MapFrom(src => src.Contact))
                // Mapping Schedules property from ClinicDto to ClinicModel
                .ForMember(dest => dest.Schedule, opt => opt.MapFrom(src => src.Schedule))
                // Mapping Departments property from ClinicDto to ClinicModel
                //.ForMember(dest => dest.Departments, opt => opt.MapFrom(src => src.Departments))
                // Mapping Services property from ClinicDto to ClinicModel
                .ForMember(dest => dest.Services, opt => opt.MapFrom(src => src.Services));

            // Mapping between AddressDto and AddressModel
            // This configuration specifies how to map from AddressDto to AddressModel
            CreateMap<ClinicAddressDto, ClinicAddressModel>();

            // Mapping between ContactDto and ContactModel
            // This configuration specifies how to map from ContactDto to ContactModel
            CreateMap<ClinicContactDto, ClinicContactModel>();

            // Mapping between ClinicScheduleDto and ClinicScheduleModel
            // This configuration specifies how to map from ClinicScheduleDto to ClinicScheduleModel
            CreateMap<ClinicScheduleDto, ClinicScheduleModel>();

            // Mapping between DepartmentDto and DepartmentModel
            // This configuration specifies how to map from DepartmentDto to DepartmentModel
            //CreateMap<ClinicDepartmentDto, ClinicDepartmentModel>();

            // Mapping between ServicesDto and ServiceModel
            // This configuration specifies how to map from ServicesDto to ServiceModel and handle ServiceType conversion
            CreateMap<ClinicServicesDto, ClinicServiceModel>()
                // Mapping ServiceType property from ServicesDto to ServiceModel
                .ForMember(dest => dest.ServiceType, opt => opt.MapFrom(src => src.ServiceType));

            // Mapping between ClinicModel and ClinicResponse
            // This configuration specifies how to map from ClinicModel to ClinicResponse for various properties
            CreateMap<ClinicModel, ClinicResponse>()
                // Mapping Address property from ClinicModel to ClinicResponse
                .ForMember(dest => dest.Address, opt => opt.MapFrom(src => src.Address))
                // Mapping Contact property from ClinicModel to ClinicResponse
                .ForMember(dest => dest.Contact, opt => opt.MapFrom(src => src.Contact))
                // Mapping Schedules property from ClinicModel to ClinicResponse
                .ForMember(dest => dest.Schedule, opt => opt.MapFrom(src => src.Schedule))
                // Mapping Departments property from ClinicModel to ClinicResponse
                //.ForMember(dest => dest.Departments, opt => opt.MapFrom(src => src.Departments))
                // Mapping Services property from ClinicModel to ClinicResponse
                .ForMember(dest => dest.Services, opt => opt.MapFrom(src => src.Services));

            // Mapping between AddressModel and AddressDto
            // This configuration specifies how to map from AddressModel to AddressDto
            CreateMap<ClinicAddressModel, ClinicAddressDto>();

            // Mapping between ContactModel and ContactDto
            // This configuration specifies how to map from ContactModel to ContactDto
            CreateMap<ClinicContactModel, ClinicContactDto>();

            // Mapping between ClinicScheduleModel and ClinicScheduleDto
            // This configuration specifies how to map from ClinicScheduleModel to ClinicScheduleDto
            CreateMap<ClinicScheduleModel, ClinicScheduleDto>();

            // Mapping between DepartmentModel and DepartmentDto
            // This configuration specifies how to map from DepartmentModel to DepartmentDto
            //CreateMap<ClinicDepartmentModel, ClinicDepartmentDto>();

            // Mapping between ServiceModel and ServicesDto
            // This configuration specifies how to map from ServiceModel to ServicesDto and handle ServiceType conversion
            CreateMap<ClinicServiceModel, ClinicServicesDto>()
                // Mapping ServiceType property from ServiceModel to ServicesDto
                .ForMember(dest => dest.ServiceType, opt => opt.MapFrom(src => src.ServiceType));

        }
    }

}
