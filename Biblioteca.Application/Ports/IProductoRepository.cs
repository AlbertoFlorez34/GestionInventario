using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Biblioteca.Domain.Entities;

namespace Biblioteca.Application.Ports
{
    public interface IProductoRepository
    {
        Producto GetById(int id);
    }
}
