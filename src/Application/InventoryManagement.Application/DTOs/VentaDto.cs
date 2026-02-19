namespace InventoryManagement.Application.DTOs
{
    public class VentaDto
    {
        public int Id { get; set; }
        public DateTime FecRegistro { get; set; }
        public decimal SubTotal { get; set; }
        public decimal Igv { get; set; }
        public decimal Total { get; set; }
        public List<VentaDetalleDto> Detalles { get; set; }
    }

    public class CreateVentaDto
    {
        public List<CreateVentaDetalleDto> Detalles { get; set; }
    }

    public class VentaDetalleDto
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

    public class CreateVentaDetalleDto
    {
        public int IdProducto { get; set; }
        public int Cantidad { get; set; }
    }
}
