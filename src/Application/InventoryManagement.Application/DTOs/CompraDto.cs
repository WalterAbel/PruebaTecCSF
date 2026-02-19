namespace InventoryManagement.Application.DTOs
{
    public class CompraDto
    {
        public int Id { get; set; }
        public DateTime FecRegistro { get; set; }
        public decimal SubTotal { get; set; }
        public decimal Igv { get; set; }
        public decimal Total { get; set; }
        public List<CompraDetalleDto> Detalles { get; set; }
    }

    public class CreateCompraDto
    {
        public List<CreateCompraDetalleDto> Detalles { get; set; }
    }

    public class CompraDetalleDto
    {
        public int Id { get; set; }
        public int IdProducto { get; set; }
        public string NombreProducto { get; set; }
        public int Cantidad { get; set; }
        public decimal Precio { get; set; }
        public decimal SubTotal { get; set; }
        public decimal Igv { get; set; }
        public decimal Total { get; set; }
    }

    public class CreateCompraDetalleDto
    {
        public int IdProducto { get; set; }
        public int Cantidad { get; set; }
        public decimal Precio { get; set; }
    }
}
