using AutoMapper;

namespace WebApplication1.Profiles
{
    public class PointOfInterestProfile : Profile
    {
        public PointOfInterestProfile()
        {
            CreateMap<Entities.PointsOfInterest, Models.PointsOfIntresetDto>().ReverseMap();
            CreateMap<Models.pointOfInterestCreationDto, Entities.PointsOfInterest>().ReverseMap();
            CreateMap<Models.PointOfInterestForUpdateDto, Entities.PointsOfInterest>().ReverseMap();

        }
    }
}
