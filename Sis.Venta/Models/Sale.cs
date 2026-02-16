using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Sis.Venta.Models
{
  public class Sale
  {

    [Required]
    public int Id { get; set; }

    [Required]
    public int VehicleId { get; set; }
    [ForeignKey("VehicleId")]
    public virtual Vehicle Vehicle { get; set; }



    [Required]
    [Column(TypeName = "decimal(18,2)")]
    public decimal SalePrice { get; set; }
    [Required]
    public DateTime SaleDate { get; set; }

    [Required]
    public int CustomerId { get; set; }
    [ForeignKey("CustomerId")]
    public virtual Customer Customer { get; set; }
  }
}