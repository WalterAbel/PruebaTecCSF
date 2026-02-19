namespace InventoryManagement.Application.DTOs
{
    public class ProductoDto
    {
        public int Id { get; set; }
        public string NombreProducto { get; set; }
        public string NroLote { get; set; }
        public DateTime FecRegistro { get; set; }
        public decimal Costo { get; set; }
        public decimal PrecioVenta { get; set; }
    }

    public class CreateProductoDto
    {
        public string NombreProducto { get; set; }
        public string NroLote { get; set; }
        public decimal Costo { get; set; }
    }

    public class UpdateProductoDto
    {
        public string NombreProducto { get; set; }
        public string NroLote { get; set; }
        public decimal Costo { get; set; }
    }
}
