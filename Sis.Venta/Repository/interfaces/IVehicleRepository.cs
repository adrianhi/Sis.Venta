using Sis.Venta.Models;
using Sis.Venta.Models.DTOs;

public interface IVehicleRepository
{
    Task<VehicleResponseDto?> GetById(int id);
    Task<VehicleResponseDto?> GetByVin(string vin);
    Task<IEnumerable<VehicleResponseDto>> GetAllAsync();
    Task<IEnumerable<VehicleResponseDto>> GetFilteredAsync(bool? isAvailable, string? brand);
    Task<VehicleResponseDto> AddAsync(Vehicle vehicle);
    Task<VehicleResponseDto> UpdateAsync(Vehicle vehicle);
}