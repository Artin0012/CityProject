using System.ComponentModel.DataAnnotations;

namespace WebApplication1.Entities;

public class City
{
    [Key]
    public int Id { get; set; }

    [Required]
    [MaxLength(50)]
    public string Name { get; set; }

    [MaxLength(200)]
    public string? Description { get; set; }




    public ICollection<PointsOfInterest> PointsOfInterests { get; set; } = new List<PointsOfInterest>();
}
