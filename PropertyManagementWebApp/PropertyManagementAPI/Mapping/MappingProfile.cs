using AutoMapper;
using PropertyManagementAPI.Models;
using PropertyManagementAPI.DTOs;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<Property, PropertyResponseDto>();

        CreateMap<PropertyCreateDto, Property>();

        CreateMap<Lease, LeaseResponseDto>();

        CreateMap<LeaseCreateDto, Lease>();
    }
}