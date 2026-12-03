using App.Datos.Interfaces;
using App.Entidades;
using App.Negocio.Interfaces;
using App.Negocio.Modelos;

namespace App.Negocio.Servicios;

public class InventarioServicio : IInventarioServicio
{

    private readonly IInventarioRepositorio _inventario;
    public InventarioServicio(IInventarioRepositorio inventario)
    {
        _inventario = inventario;
    }

    public Task<List<Inventario>> ObtenerInventarioAsync() => _inventario.ListarInventarioAsync();
}