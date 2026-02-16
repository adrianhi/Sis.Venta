using Sis.Venta.Models.DTOs;

namespace Sis.Venta.Service.interfaces;

public interface ICustomerService
{
  Task<IEnumerable<CustomerResponseDto>> GetAllAsync();
  Task<CustomerResponseDto?> GetById(int id);
  Task<CustomerResponseDto> CreateAsync(CustomerRequestDto request);
  Task<CustomerResponseDto> UpdateAsync(int id, CustomerRequestDto request);
  Task<bool> DeleteAsync(int id);
}
