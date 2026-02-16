using Microsoft.EntityFrameworkCore;
using System.Linq;
using Sis.Venta.Models;
using Sis.Venta.Models.Context;
using Sis.Venta.Models.DTOs;

namespace Sis.Venta.Repository;

public class VehicleRepository : IVehicleRepository
{
  private readonly AppDbContext _context;

  public VehicleRepository(AppDbContext context)
  {
    _context = context;
  }

  public async Task<VehicleResponseDto?> GetById(int id)
  {
    var vehicle = await _context.Vehicles.AsNoTracking().FirstOrDefaultAsync(v => v.Id == id);
    if (vehicle == null) return null;

    return MapToDto(vehicle);
  }

  public async Task<VehicleResponseDto?> GetByVin(string vin)
  {
    var vehicle = await _context.Vehicles.AsNoTracking().FirstOrDefaultAsync(v => v.VIN == vin);
    if (vehicle == null) return null;

    return MapToDto(vehicle);
  }

  public async Task<IEnumerable<VehicleResponseDto>> GetAllAsync()
  {
    var vehicles = await _context.Vehicles.ToListAsync();
    return vehicles.Select(MapToDto);
  }

  public async Task<VehicleResponseDto> AddAsync(Vehicle vehicle)
  {
    _context.Vehicles.Add(vehicle);
    await _context.SaveChangesAsync();
    return MapToDto(vehicle);
  }

  public async Task<VehicleResponseDto> UpdateAsync(Vehicle vehicle)
  {
    _context.Vehicles.Update(vehicle);
    await _context.SaveChangesAsync();
    return MapToDto(vehicle);
  }

  public async Task<IEnumerable<VehicleResponseDto>> GetFilteredAsync(bool? isAvailable, string? brand)
  {
    var query = _context.Vehicles.AsNoTracking().AsQueryable();

    if (isAvailable.HasValue)
    {
      query = query.Where(v => v.IsAvailable == isAvailable.Value);
    }

    if (!string.IsNullOrWhiteSpace(brand))
    {
      query = query.Where(v => EF.Functions.Like(v.Brand, $"%{brand}%"));
    }

    var vehicles = await query.ToListAsync();
    return vehicles.Select(MapToDto);
  }

  private static VehicleResponseDto MapToDto(Vehicle v)
  {
    return new VehicleResponseDto
    {
      Id = v.Id,
      Brand = v.Brand,
      Model = v.Model,
      Year = v.Year,
      Price = v.Price,
      VIN = v.VIN,
      IsAvailable = v.IsAvailable
    };
  }
}