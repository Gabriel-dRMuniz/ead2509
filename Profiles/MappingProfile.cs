using ApiFut.DTOS;
using ApiFut.Models;
using AutoMapper;

namespace ApiFut.Profiles
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // Liga
            CreateMap<LigaCreateDto, Liga>();
            CreateMap<Liga, LigaReadDto>();

            // Time
            CreateMap<Time, TimeReadDto>()
                .ForMember(dest => dest.LigaNome, opt => opt.MapFrom(src => src.Liga.Nome));
            CreateMap<TimeCreateDto, Time>();
        }
    }
}
