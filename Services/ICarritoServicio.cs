using MuebleriaEcommerce.Models;

namespace MuebleriaEcommerce.Services
{
    public interface ICarritoServicio
    {
        Task<IEnumerable<ItemCarrito>> ObtenerItemsAsync();
        Task AgregarItemAsync(int productoId, int cantidad);
        Task ActualizarCantidadAsync(int productoId, int cantidad);
        Task EliminarItemAsync(int productoId);
        Task LimpiarCarritoAsync();
        Task FusionarCarritoInvitadoAsync(string usuarioId);
        Task<int> ObtenerCantidadTotalItemsAsync();
    }
}
