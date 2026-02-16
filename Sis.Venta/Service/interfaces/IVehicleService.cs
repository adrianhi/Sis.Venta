
using Sis.Venta.Models;
using Sis.Venta.Models.DTOs;

public interface IVehicleService
{
  Task<VehicleResponseDto> CreateVehicleAsync(Vehicle vehicle);
  Task<VehicleResponseDto> UpdateAsync(Vehicle vehicle);
  Task<IEnumerable<VehicleResponseDto>> GetAllAsync();
  Task<IEnumerable<VehicleResponseDto>> GetFilteredAsync(bool? isAvailable, string? brand);
  Task<VehicleResponseDto?> GetById(int id);

  Task<VehicleResponseDto?> GetByVin(string vin);
}