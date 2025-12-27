namespace WebApplication1.Models;

public class CityDto
{
    public int Id { get; set; }
    public string Name { get; set; }=string.Empty;
    public string? Description { get; set; }

    public int NumberOfPoints
    {
        get
        {
            return PointsOfInterests.Count;
        }
    }


    public ICollection<PointsOfIntresetDto> PointsOfInterests { get; set; } = new List<PointsOfIntresetDto>();
}