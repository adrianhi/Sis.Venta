namespace Sis.Venta.Models.DTOs;

public class VehicleResponseDto
{
  public int Id { get; set; }
  public string Brand { get; set; } = string.Empty;
  public string Model { get; set; } = string.Empty;
  public int Year { get; set; }
  public string VIN { get; set; } = string.Empty;
  public decimal Price { get; set; }
  public bool IsAvailable { get; set; } = true;
  public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
