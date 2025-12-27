using System.ComponentModel.DataAnnotations;

namespace WebApplication1.Models;
public class pointOfInterestCreationDto
{
    [Required]
    [MaxLength(50)]
    public string Name { get; set; } = String.Empty;
    
    [MaxLength(200)]
    public string? Description { get; set; }
}