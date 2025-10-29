using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Moq;
using Xunit;
using Biblioteca.Application.Ports;
using Biblioteca.Application.UseCases.ConsultarProductoPorId;
using Biblioteca.Domain.Entities;
using Biblioteca.Domain.Exceptions;

namespace Biblioteca.Tests.UseCases.ConsultarProductoPorId
{
    public class ConsultarProductoPorIdUseCaseTests
    {
        [Fact]
        public void Execute_ProductoExiste_DevuelveDto()
        {
            // Arrange
            var producto = new Producto { Id = 1, Nombre = "Lapiz", Activo = true };
            var repoMock = new Mock<IProductoRepository>();
            repoMock.Setup(r => r.GetById(1)).Returns(producto);

            var useCase = new ConsultarProductoPorIdUseCase(repoMock.Object);

            // Act
            var resultado = useCase.Execute(1);

            // Assert
            Assert.NotNull(resultado);
            Assert.Equal(1, resultado.Id);
            Assert.Equal("Lapiz", resultado.Nombre);
        }

        [Fact]
        public void Execute_ProductoNoExiste_LanzaExcepcion()
        {
            // Arrange
            var repoMock = new Mock<IProductoRepository>();
            repoMock.Setup(r => r.GetById(99)).Returns((Producto)null);

            var useCase = new ConsultarProductoPorIdUseCase(repoMock.Object);

            // Act & Assert
            Assert.Throws<ProductoNoEncontradoException>(() => useCase.Execute(99));
        }

        [Fact]
        public void Execute_ProductoInactivo_LanzaExcepcion()
        {
            // Arrange
            var producto = new Producto { Id = 2, Nombre = "Cuaderno", Activo = false };
            var repoMock = new Mock<IProductoRepository>();
            repoMock.Setup(r => r.GetById(2)).Returns(producto);

            var useCase = new ConsultarProductoPorIdUseCase(repoMock.Object);

            // Act & Assert
            Assert.Throws<ProductoNoEncontradoException>(() => useCase.Execute(2));
        }
    }
}
