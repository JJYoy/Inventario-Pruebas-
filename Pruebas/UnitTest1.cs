using Xunit;
using Inventario.BL;
using Inventario.MODEL;


namespace Pruebas
{
    public class UnitTest1
    {
        [Fact]
        public void Probar_AgregarProducto()
        {
            // Arrange
            var gestor = new GestorInventario();
            var prod = new Producto
            {
                Id = 3,
                Nombre = "Teclado Mecanico",
                Categoria = "Tecnología",
                Precio = 45.50,
                Stock = 12
            };

            // Act
            gestor.AgregarProducto(prod);
            var lista = gestor.ObtenerProductos();

            // Assert
            Assert.Equal(3, lista.Count);
            Assert.Equal("Teclado Mecanico", lista[2].Nombre);
            Assert.Equal(45.50, lista[2].Precio);
        }

        [Fact]
        public void Probar_EliminarProducto()
        {
            // Arrange
            var gestor = new GestorInventario();
            int idParaBorrar = 1; // La Laptop

            // Act
            gestor.EliminarProducto(idParaBorrar);
            var lista = gestor.ObtenerProductos();

            // Assert
            Assert.Single(lista); // Solo debería quedar 1 producto
            Assert.Equal(2, lista[0].Id); // El que queda debe ser el ID 2
        }

        [Fact]
        public void Probar_BusquedaNombre()
        {
            // Arrange
            var gestor = new GestorInventario();
            string nombreABuscar = "Smartphone";

            // Act
            var resultado = gestor.BuscarProductosPorNombre(nombreABuscar);

            // Assert
            Assert.Single(resultado);
            Assert.Equal("Smartphone", resultado[0].Nombre);
            Assert.Equal("Papelería", resultado[0].Categoria);
        }

        [Fact]
        public void Probar_BusquedaCategoria()
        {
            // Arrange
            var gestor = new GestorInventario();
            string catABuscar = "Tecnología";

            // Act
            var resultado = gestor.BuscarProductosPorCategoria(catABuscar);

            // Assert
            Assert.Single(resultado);
            Assert.Equal("Laptop", resultado[0].Nombre);
            Assert.Equal(999.99, resultado[0].Precio);
        }

        [Fact]
        public void Probar_ObtenerTodos()
        {
            // Arrange
            var gestor = new GestorInventario();

            // Act
            var lista = gestor.ObtenerProductos();

            // Assert
            Assert.Equal(2, lista.Count);
            Assert.Equal("Laptop", lista[0].Nombre);
            Assert.Equal("Smartphone", lista[1].Nombre);
        }
    }
}
