using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MuebleriaEcommerce.Models
{
    public class ItemCarrito
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int CarritoId { get; set; }

        [ForeignKey("CarritoId")]
        public virtual Carrito? Carrito { get; set; }

        [Required]
        public int ProductoId { get; set; }

        [ForeignKey("ProductoId")]
        public virtual Producto? Producto { get; set; }

        [Required(ErrorMessage = "La cantidad es requerida.")]
        [Range(1, 100, ErrorMessage = "La cantidad debe ser entre 1 y 100.")]
        public int Cantidad { get; set; }
    }
}
