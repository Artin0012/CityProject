using static WebApplication1.Models.CityDto;

namespace WebApplication1.Models;

public class CitisDataStore
{
    public List<CityDto> cities { get; set; }

    public static CitisDataStore curent { get; } = new CitisDataStore();

    public CitisDataStore()
    {
        cities = new List<CityDto>()
        {
            new CityDto()
            {
                Id = 1, Name = "London", Description = "holy moly",
                PointsOfInterests = new List<PointsOfIntresetDto>()
                {
                    new PointsOfIntresetDto()
                    {
                        Id = 1,
                        Name = "jahai didani",
                        Description = "this is jahai didani 1 ",
                    },
                    new PointsOfIntresetDto()
                    {
                        Id = 2,
                        Name = "jahai didani",
                        Description = "this is jahai didani 2 ",
                    }
                }
            },

            new CityDto()
            {
                Id = 2, Name = "Uk", Description = "holy moly",
                PointsOfInterests = new List<PointsOfIntresetDto>()
                {
                    new PointsOfIntresetDto()
                    {
                        Id = 3,
                        Name = "jahai didani",
                        Description = "this is jahai didani 3 ",
                    },
                    new PointsOfIntresetDto()
                    {
                        Id = 4,
                        Name = "jahai didani",
                        Description = "this is jahai didani 4 ",
                    }
                }
            },
            new CityDto()
            {
                Id = 3, Name = "Brizel", Description = "holy moly",
                PointsOfInterests = new List<PointsOfIntresetDto>()
                {
                    new PointsOfIntresetDto()
                    {
                        Id = 5,
                        Name = "jahai didani",
                        Description = "this is jahai didani 5 ",
                    },
                    new PointsOfIntresetDto()
                    {
                        Id = 6,
                        Name = "jahai didani",
                        Description = "this is jahai didani 6 ",
                    }
                }
            },
        };
    }
}