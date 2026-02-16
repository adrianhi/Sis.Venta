using System.ComponentModel.DataAnnotations;
using Sis.Venta.Models;
using Sis.Venta.Models.DTOs;
using Sis.Venta.Repository.interfaces;
using Sis.Venta.Service.interfaces;

namespace Sis.Venta.Service;

public class CustomerServiceImpl : ICustomerService
{
  private readonly ICustomerRepository _repository;

  public CustomerServiceImpl(ICustomerRepository repository)
  {
    _repository = repository;
  }

  public async Task<IEnumerable<CustomerResponseDto>> GetAllAsync()
  {
    return await _repository.GetAllAsync();
  }

  public async Task<CustomerResponseDto?> GetById(int id)
  {
    return await _repository.GetById(id);
  }

  private void ValidateRequest(CustomerRequestDto request)
  {
    if (request == null) throw new ValidationException("Request cannot be null.");
    if (string.IsNullOrWhiteSpace(request.FullName)) throw new ValidationException("FullName is required.");
    if (string.IsNullOrWhiteSpace(request.Email)) throw new ValidationException("Email is required.");
    if (string.IsNullOrWhiteSpace(request.Phone)) throw new ValidationException("Phone is required.");
    if (string.IsNullOrWhiteSpace(request.DocumentNumber)) throw new ValidationException("DocumentNumber is required.");

    var emailAttribute = new EmailAddressAttribute();
    if (!emailAttribute.IsValid(request.Email)) throw new ValidationException("Email is not valid.");
  }

  public async Task<CustomerResponseDto> CreateAsync(CustomerRequestDto request)
  {
    ValidateRequest(request);

    var existing = await _repository.GetByDocumentNumber(request.DocumentNumber);
    if (existing != null) throw new InvalidOperationException($"Customer with document '{request.DocumentNumber}' already exists.");

    var customer = new Customer
    {
      FullName = request.FullName,
      Email = request.Email,
      Phone = request.Phone,
      DocumentNumber = request.DocumentNumber,
      CreatedAt = DateTime.UtcNow
    };

    return await _repository.AddAsync(customer);
  }

  public async Task<CustomerResponseDto> UpdateAsync(int id, CustomerRequestDto request)
  {
    ValidateRequest(request);

    var existing = await _repository.GetById(id);
    if (existing == null) throw new KeyNotFoundException($"Customer with ID {id} not found.");

    var byDoc = await _repository.GetByDocumentNumber(request.DocumentNumber);
    if (byDoc != null && byDoc.Id != id) throw new InvalidOperationException($"Customer with document '{request.DocumentNumber}' already exists.");

    var customer = new Customer
    {
      Id = id,
      FullName = request.FullName,
      Email = request.Email,
      Phone = request.Phone,
      DocumentNumber = request.DocumentNumber,
      CreatedAt = existing.CreatedAt
    };

    return await _repository.UpdateAsync(customer);
  }

  public async Task<bool> DeleteAsync(int id)
  {
    return await _repository.DeleteAsync(id);
  }
}

