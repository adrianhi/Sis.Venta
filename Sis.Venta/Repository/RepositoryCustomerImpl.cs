using Microsoft.EntityFrameworkCore;
using Sis.Venta.Models;
using Sis.Venta.Models.Context;
using Sis.Venta.Models.DTOs;
using Sis.Venta.Repository.interfaces;

namespace Sis.Venta.Repository;

public class CustomerRepository : ICustomerRepository
{
  private readonly AppDbContext _context;

  public CustomerRepository(AppDbContext context)
  {
    _context = context;
  }

  public async Task<CustomerResponseDto?> GetById(int id)
  {
    var customer = await _context.Customers.AsNoTracking().FirstOrDefaultAsync(c => c.Id == id);
    if (customer == null) return null;
    return MapToDto(customer);
  }

  public async Task<CustomerResponseDto?> GetByDocumentNumber(string documentNumber)
  {
    var customer = await _context.Customers.AsNoTracking().FirstOrDefaultAsync(c => c.DocumentNumber == documentNumber);
    if (customer == null) return null;
    return MapToDto(customer);
  }

  public async Task<IEnumerable<CustomerResponseDto>> GetAllAsync()
  {
    var customers = await _context.Customers.AsNoTracking().ToListAsync();
    return customers.Select(MapToDto);
  }

  public async Task<CustomerResponseDto> AddAsync(Customer customer)
  {
    _context.Customers.Add(customer);
    await _context.SaveChangesAsync();
    return MapToDto(customer);
  }

  public async Task<CustomerResponseDto> UpdateAsync(Customer customer)
  {
    _context.Customers.Update(customer);
    await _context.SaveChangesAsync();
    return MapToDto(customer);
  }

  public async Task<bool> DeleteAsync(int id)
  {
    var customer = await _context.Customers.FindAsync(id);
    if (customer == null) return false;
    _context.Customers.Remove(customer);
    await _context.SaveChangesAsync();
    return true;
  }

  private static CustomerResponseDto MapToDto(Customer c)
  {
    return new CustomerResponseDto
    {
      Id = c.Id,
      FullName = c.FullName,
      Email = c.Email,
      Phone = c.Phone,
      DocumentNumber = c.DocumentNumber,
      CreatedAt = c.CreatedAt
    };
  }
}
