using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplication1.Entities;

public class PointsOfInterest
{
    [Key]
    public int Id { get; set; }

    [Required]
    [MaxLength(50)]
    public string Name { get; set; }

    [MaxLength(200)]
    public string? Description { get; set; }



    //Relation 1-chand
    [ForeignKey("CityId")]
    public City? City { get; set; }
    public int CityId { get; set; }


}