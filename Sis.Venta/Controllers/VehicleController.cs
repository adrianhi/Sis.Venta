using Microsoft.AspNetCore.Mvc;
using Sis.Venta.Models;
using Sis.Venta.Models.DTOs;

namespace Sis.Venta.Controllers;

[ApiController]
[Route("api/[controller]")]
public class VehicleController : ControllerBase
{
  private readonly IVehicleService _service;

  public VehicleController(IVehicleService service)
  {
    _service = service;
  }

  [HttpGet]
  public async Task<ActionResult<IEnumerable<VehicleResponseDto>>> GetAll([FromQuery] bool? isAvailable, [FromQuery] string? brand)
  {
    try
    {
      var vehicles = await _service.GetFilteredAsync(isAvailable, brand);
      return Ok(vehicles);
    }
    catch (Exception ex)
    {
      return StatusCode(500, new { message = "An error occurred while retrieving vehicles.", details = ex.Message });
    }
  }

  [HttpGet("{id}")]
  public async Task<ActionResult<VehicleResponseDto>> GetById(int id)
  {
    try
    {
      var vehicle = await _service.GetById(id);
      if (vehicle == null)
      {
        return NotFound(new { message = $"Vehicle with ID {id} not found." });
      }
      return Ok(vehicle);
    }
    catch (Exception ex)
    {
      return StatusCode(500, new { message = "An error occurred while retrieving the vehicle.", details = ex.Message });
    }
  }

  [HttpPost]
  public async Task<ActionResult<VehicleResponseDto>> Create([FromBody] VehicleRequestDto request)
  {
    if (!ModelState.IsValid)
    {
      return BadRequest(ModelState);
    }

    try
    {
      var existingVehicle = await _service.GetByVin(request.VIN);
      if (existingVehicle != null)
      {
        return Conflict(new { message = $"Vehicle with VIN '{request.VIN}' already exists." });
      }

      var vehicle = new Vehicle
      {
        Brand = request.Brand,
        Model = request.Model,
        Year = request.Year,
        Price = request.Price,
        VIN = request.VIN,
        IsAvailable = true,
        CreatedAt = DateTime.UtcNow
      };

      var createdVehicle = await _service.CreateVehicleAsync(vehicle);
      return CreatedAtAction(nameof(GetById), new { id = createdVehicle.Id }, createdVehicle);
    }
    catch (Exception ex)
    {
      return StatusCode(500, new { message = "An error occurred while creating the vehicle.", details = ex.Message });
    }
  }

  [HttpPut("{id}")]
  public async Task<ActionResult<VehicleResponseDto>> Update(int id, [FromBody] VehicleRequestDto request)
  {
    if (!ModelState.IsValid)
    {
      return BadRequest(ModelState);
    }

    try
    {
      var existingVehicleDto = await _service.GetById(id);
      if (existingVehicleDto == null)
      {
        return NotFound(new { message = $"Vehicle with ID {id} not found." });
      }

      if (!existingVehicleDto.IsAvailable)
      {
        return Conflict(new { message = "Cannot update a vehicle that has already been sold." });
      }

      if (existingVehicleDto.VIN != request.VIN)
      {
        var vinCheck = await _service.GetByVin(request.VIN);
        if (vinCheck != null && vinCheck.Id != id)
        {
          return Conflict(new { message = $"Vehicle with VIN '{request.VIN}' already exists." });
        }
      }



      var vehicleToUpdate = new Vehicle
      {
        Id = id,
        Brand = request.Brand,
        Model = request.Model,
        Year = request.Year,
        Price = request.Price,
        VIN = request.VIN,
        IsAvailable = existingVehicleDto.IsAvailable,
        CreatedAt = existingVehicleDto.CreatedAt
      };

      var updated = await _service.UpdateAsync(vehicleToUpdate);
      return Ok(updated);
    }
    catch (Exception ex)
    {
      return StatusCode(500, new { message = "An error occurred while updating the vehicle.", details = ex.Message });
    }
  }


}
