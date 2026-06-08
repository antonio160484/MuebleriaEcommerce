using Microsoft.AspNetCore.Http;
using MuebleriaEcommerce.Models;

namespace MuebleriaEcommerce.Services
{
    public interface IProductoServicio
    {
        Task<IEnumerable<Producto>> ObtenerTodosAsync(string? buscar = null, string? material = null);
        Task<Producto?> ObtenerPorIdAsync(int id);
        Task CrearAsync(Producto producto, List<IFormFile> fotos);
        Task EditarAsync(Producto producto, List<IFormFile>? nuevasFotos, List<int>? fotosAEliminar);
        Task EliminarAsync(int id);
        Task<IEnumerable<string>> ObtenerMaterialesAsync();
    }
}
