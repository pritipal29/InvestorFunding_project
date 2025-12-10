using AutoMapper;
using InvestorFunding_Project.DTOs;
using InvestorFunding_Project.Models;

namespace InvestorFunding_Project.Mappings;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<Investor, InvestorDto>();
        CreateMap<InvestorCreateDto, Investor>();
        CreateMap<InvestorUpdateDto, Investor>();

        CreateMap<Deal, DealDto>();
        CreateMap<DealCreateDto, Deal>();
        CreateMap<DealUpdateDto, Deal>();

        CreateMap<Contact, ContactDto>();
        CreateMap<ContactCreateDto, Contact>();
        CreateMap<ContactUpdateDto, Contact>();

        CreateMap<Club, ClubDto>();
        CreateMap<ClubCreateDto, Club>();
        CreateMap<ClubUpdateDto, Club>();

        CreateMap<Pitch, PitchDto>();
        CreateMap<PitchCreateDto, Pitch>();
        CreateMap<PitchUpdateDto, Pitch>();
    }
}

