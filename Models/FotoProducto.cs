using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MuebleriaEcommerce.Models
{
    public class FotoProducto
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string RutaRelativa { get; set; } = string.Empty;

        [Required]
        public int ProductoId { get; set; }

        [ForeignKey("ProductoId")]
        public virtual Producto? Producto { get; set; }
    }
}
