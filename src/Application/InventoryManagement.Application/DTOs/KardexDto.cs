namespace InventoryManagement.Application.DTOs
{
    public class KardexDto
    {
        public int IdProducto { get; set; }
        public string NombreProducto { get; set; }
        public int StockActual { get; set; }
        public decimal Costo { get; set; }
        public decimal PrecioVenta { get; set; }
    }

    public class MovimientoDto
    {
        public DateTime FechaRegistro { get; set; }
        public string TipoMovimiento { get; set; }
        public int Cantidad { get; set; }
    }
}
