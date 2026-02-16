using Sis.Venta.Models;
using Sis.Venta.Models.DTOs;

public class VehicleService : IVehicleService
{
  private readonly IVehicleRepository _repository;

  public VehicleService(IVehicleRepository repository)
  {
    _repository = repository;
  }

  public async Task<VehicleResponseDto> CreateVehicleAsync(Vehicle vehicle)
  {
    vehicle.IsAvailable = true;

    if (vehicle.Price < 0)
      throw new ArgumentException("El precio no puede ser un valor negativo.");

    if (vehicle.Year > DateTime.Now.Year)
      throw new ArgumentException("El año del vehículo no puede ser mayor al año actual.");

    var existingVehicle = await _repository.GetById(vehicle.Id);
    if (existingVehicle != null)
      throw new InvalidOperationException("El ID proporcionado ya existe en el sistema.");

    vehicle.CreatedAt = DateTime.Now;

    return await _repository.AddAsync(vehicle);
  }

  public async Task<VehicleResponseDto> UpdateAsync(Vehicle vehicle)
  {
    var existing = await _repository.GetById(vehicle.Id);
    if (existing == null) throw new Exception("Vehículo no encontrado");
    if (vehicle.Price < 0)
      throw new ArgumentException("El precio no puede ser un valor negativo.");

    if (vehicle.Year > DateTime.Now.Year)
      throw new ArgumentException("El año del vehículo no puede ser mayor al año actual.");

    var existingVehicle = await _repository.GetById(vehicle.Id);
    if (existingVehicle == null)
      throw new KeyNotFoundException("El vehículo con el ID proporcionado no existe.");

    return await _repository.UpdateAsync(vehicle);
  }

  public async Task<IEnumerable<VehicleResponseDto>> GetAllAsync()
  {
    return await _repository.GetAllAsync();
  }

  public async Task<IEnumerable<VehicleResponseDto>> GetFilteredAsync(bool? isAvailable, string? brand)
  {
    return await _repository.GetFilteredAsync(isAvailable, brand);
  }

  public async Task<VehicleResponseDto?> GetById(int id)
  {
    return await _repository.GetById(id);
  }

  public async Task<VehicleResponseDto?> GetByVin(string vin)
  {
    return await _repository.GetByVin(vin);
  }

 
}