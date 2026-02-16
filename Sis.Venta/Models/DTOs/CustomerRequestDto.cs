using System.ComponentModel.DataAnnotations;

namespace Sis.Venta.Models.DTOs;

public class CustomerRequestDto
{
  [Required]
  [StringLength(150)]
  public string FullName { get; set; } = string.Empty;

  [Required]
  [EmailAddress]
  public string Email { get; set; } = string.Empty;

  [Required]
  public string Phone { get; set; } = string.Empty;

  [Required]
  [StringLength(20)]
  public string DocumentNumber { get; set; } = string.Empty;
}
