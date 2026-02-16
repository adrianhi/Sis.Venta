using System.ComponentModel.DataAnnotations;

namespace Sis.Venta.Models
{
  public class Customer
  {
    [Required]
    public int Id { get; set; }
    [Required]
    [StringLength(150)]

    public string FullName { get; set; }
    [Required]

    public string Email { get; set; }
    [Required]

    public string Phone { get; set; }

    [Required]
    [StringLength(20)]
    public string DocumentNumber { get; set; }

    [Required]
    public DateTime CreatedAt { get; set; }

    public virtual ICollection<Sale> Sales { get; set; } = new List<Sale>();
  }
}