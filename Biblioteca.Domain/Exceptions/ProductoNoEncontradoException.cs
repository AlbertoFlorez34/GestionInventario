using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Biblioteca.Domain.Exceptions
{
    public class ProductoNoEncontradoException : Exception
    {
        public ProductoNoEncontradoException(int id)
            : base($"Producto con Id {id} no encontrado.")
        {
        }
    }
}
