namespace WebApplication1.Models;

public class PointsOfIntresetDto
{
    public int Id { get; set; }
    public string Name { get; set; } = String.Empty;
    public string? Description { get; set; }

    public int NumberOfPoints
    {
        get
        {
            return PointsOfIntresets.Count;
        }
    }

    public ICollection<PointsOfIntresetDto> PointsOfIntresets { get; set; } = new List<PointsOfIntresetDto>();
    
}