using AutoMapper;


namespace WebApplication1.Profiles
{
    public class CityProfile : Profile
    {
        public CityProfile()
        {
            CreateMap<Entities.City, Models.CityWithoutPointOfInterestDto>().ReverseMap();
            CreateMap<Entities.City,Models.CityDto>().ReverseMap();
        }
    }
}
