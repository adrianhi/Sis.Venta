using Sis.Venta.Models;
using Sis.Venta.Models.DTOs;

namespace Sis.Venta.Repository.interfaces;

public interface ICustomerRepository
{
  Task<CustomerResponseDto?> GetById(int id);
  Task<CustomerResponseDto?> GetByDocumentNumber(string documentNumber);
  Task<IEnumerable<CustomerResponseDto>> GetAllAsync();
  Task<CustomerResponseDto> AddAsync(Customer customer);
  Task<CustomerResponseDto> UpdateAsync(Customer customer);
  Task<bool> DeleteAsync(int id);
}
