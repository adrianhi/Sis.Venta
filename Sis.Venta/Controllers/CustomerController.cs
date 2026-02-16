using Microsoft.AspNetCore.Mvc;
using Sis.Venta.Models;
using System.ComponentModel.DataAnnotations;
using Sis.Venta.Models.DTOs;
using Sis.Venta.Service.interfaces;

namespace Sis.Venta.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CustomerController : ControllerBase
{
  private readonly ICustomerService _service;

  public CustomerController(ICustomerService service)
  {
    _service = service;
  }

  [HttpGet]
  public async Task<ActionResult<IEnumerable<CustomerResponseDto>>> GetAll()
  {
    try
    {
      var customers = await _service.GetAllAsync();
      return Ok(customers);
    }
    catch (Exception ex)
    {
      return StatusCode(500, new { message = "An error occurred while retrieving customers.", details = ex.Message });
    }
  }

  [HttpGet("{id}")]
  public async Task<ActionResult<CustomerResponseDto>> GetById(int id)
  {
    try
    {
      var customer = await _service.GetById(id);
      if (customer == null) return NotFound(new { message = $"Customer with ID {id} not found." });
      return Ok(customer);
    }
    catch (Exception ex)
    {
      return StatusCode(500, new { message = "An error occurred while retrieving the customer.", details = ex.Message });
    }
  }

  [HttpPost]
  public async Task<ActionResult<CustomerResponseDto>> Create([FromBody] CustomerRequestDto request)
  {
    if (!ModelState.IsValid) return BadRequest(ModelState);

    try
    {
      try
      {
        var created = await _service.CreateAsync(request);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
      }
      catch (ValidationException ve)
      {
        return BadRequest(new { message = ve.Message });
      }
      catch (InvalidOperationException ioe)
      {
        return Conflict(new { message = ioe.Message });
      }
    }
    catch (Exception ex)
    {
      return StatusCode(500, new { message = "An error occurred while creating the customer.", details = ex.Message });
    }
  }

  [HttpPut("{id}")]
  public async Task<ActionResult<CustomerResponseDto>> Update(int id, [FromBody] CustomerRequestDto request)
  {
    if (!ModelState.IsValid) return BadRequest(ModelState);

    try
    {
      try
      {
        var updated = await _service.UpdateAsync(id, request);
        return Ok(updated);
      }
      catch (ValidationException ve)
      {
        return BadRequest(new { message = ve.Message });
      }
      catch (KeyNotFoundException knf)
      {
        return NotFound(new { message = knf.Message });
      }
      catch (InvalidOperationException ioe)
      {
        return Conflict(new { message = ioe.Message });
      }
    }
    catch (Exception ex)
    {
      return StatusCode(500, new { message = "An error occurred while updating the customer.", details = ex.Message });
    }
  }

  [HttpDelete("{id}")]
  public async Task<ActionResult> Delete(int id)
  {
    try
    {
      try
      {
        var deleted = await _service.DeleteAsync(id);
        if (!deleted) return NotFound(new { message = $"Customer with ID {id} not found." });
        return NoContent();
      }
      catch (Exception ex)
      {
        return StatusCode(500, new { message = "An error occurred while deleting the customer.", details = ex.Message });
      }
    }
    catch (Exception ex)
    {
      return StatusCode(500, new { message = "An error occurred while deleting the customer.", details = ex.Message });
    }
  }
}
