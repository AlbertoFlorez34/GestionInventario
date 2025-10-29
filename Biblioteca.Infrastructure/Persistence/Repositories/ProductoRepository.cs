using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Biblioteca.Application.Ports;
using Biblioteca.Domain.Entities;

namespace Biblioteca.Infrastructure.Persistence.Repositories
{
    public class ProductoRepository : IProductoRepository
    {
        private readonly List<Producto> _productos;

        public ProductoRepository()
        {
            _productos = new List<Producto>
            {
                new Producto { Id = 1, Nombre = "Lapiz", Categoria = "Papeleria", Precio = 100, CantidadActual = 50, StockMinimo = 10 },
                new Producto { Id = 2, Nombre = "Cuaderno", Categoria = "Papeleria", Precio = 200, CantidadActual = 5, StockMinimo = 10 },
            };
        }

        public Producto GetById(int id)
        {
            return _productos.FirstOrDefault(p => p.Id == id);
        }
    }
}
