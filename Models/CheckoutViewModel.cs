using System.ComponentModel.DataAnnotations;

namespace MuebleriaEcommerce.Models
{
    public class CheckoutViewModel
    {
        [Required(ErrorMessage = "El nombre completo es obligatorio.")]
        [Display(Name = "Nombre Completo")]
        public string NombreCompleto { get; set; } = string.Empty;

        [Required(ErrorMessage = "El teléfono es obligatorio para coordinar la entrega.")]
        [Phone(ErrorMessage = "El formato de teléfono no es válido.")]
        [Display(Name = "Teléfono")]
        public string Telefono { get; set; } = string.Empty;

        [Required(ErrorMessage = "Debe elegir un método de entrega.")]
        [Display(Name = "Método de Entrega")]
        public string MetodoEntrega { get; set; } = "Retiro"; // "Retiro" o "Envio"

        // Campos condicionales para envío a domicilio
        [Display(Name = "Dirección (Calle y Altura)")]
        public string? Direccion { get; set; }

        [Display(Name = "Localidad / Ciudad")]
        public string? Ciudad { get; set; }

        [Display(Name = "Código Postal")]
        public string? CodigoPostal { get; set; }

        [Display(Name = "Notas o aclaraciones para la entrega (Opcional)")]
        public string? Notas { get; set; }
    }
}
