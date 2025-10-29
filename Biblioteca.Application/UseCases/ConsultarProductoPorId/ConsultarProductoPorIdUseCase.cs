using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Biblioteca.Application.DTOs;
using Biblioteca.Application.Ports;
using Biblioteca.Domain.Exceptions;

namespace Biblioteca.Application.UseCases.ConsultarProductoPorId
{
    public class ConsultarProductoPorIdUseCase
    {
        private readonly IProductoRepository _repository;

        public ConsultarProductoPorIdUseCase(IProductoRepository repository)
        {
            _repository = repository;
        }

        public ProductoDto Execute(int id)
        {
            var producto = _repository.GetById(id);
            if (producto == null || !producto.Activo)
                throw new ProductoNoEncontradoException(id);

            return new ProductoDto
            {
                Id = producto.Id,
                Nombre = producto.Nombre,
                Categoria = producto.Categoria,
                Precio = producto.Precio,
                CantidadActual = producto.CantidadActual,
                StockMinimo = producto.StockMinimo
            };
        }
    }
}
