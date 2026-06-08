using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MuebleriaEcommerce.Models
{
    public class Producto
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "El título es obligatorio.")]
        [StringLength(100, ErrorMessage = "El título no puede superar los 100 caracteres.")]
        public string Titulo { get; set; } = string.Empty;

        [Required(ErrorMessage = "La descripción es obligatoria.")]
        public string Descripcion { get; set; } = string.Empty;

        [Required(ErrorMessage = "El precio es obligatorio.")]
        [Range(0.01, 99999999, ErrorMessage = "El precio debe ser un número positivo mayor a cero.")]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Precio { get; set; }

        [Required(ErrorMessage = "El material es obligatorio.")]
        [StringLength(50, ErrorMessage = "El material no puede superar los 50 caracteres.")]
        public string Material { get; set; } = string.Empty;

        [Required(ErrorMessage = "Las dimensiones son obligatorias.")]
        [StringLength(50, ErrorMessage = "Las dimensiones no pueden superar los 50 caracteres.")]
        public string Dimensiones { get; set; } = string.Empty;

        // Guarda colores predefinidos seleccionados y colores personalizados, separados por comas
        [StringLength(250, ErrorMessage = "La lista de colores no puede superar los 250 caracteres.")]
        public string Colores { get; set; } = string.Empty;

        // Relación de uno a muchos: un producto puede tener una o varias fotos
        public virtual ICollection<FotoProducto> Fotos { get; set; } = new List<FotoProducto>();
    }
}
