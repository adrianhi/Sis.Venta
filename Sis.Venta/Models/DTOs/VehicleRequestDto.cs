using System.ComponentModel.DataAnnotations;

namespace Sis.Venta.Models.DTOs;

public class VehicleRequestDto
{
  [Required]
  [StringLength(100)]
  public string Brand { get; set; } = string.Empty;

  [Required]
  [StringLength(100)]
  public string Model { get; set; } = string.Empty;

  [Required]
  public int Year { get; set; }

  [Required]
  public decimal Price { get; set; }

  [Required]
  [StringLength(100)]
  public string VIN { get; set; } = string.Empty;
}
