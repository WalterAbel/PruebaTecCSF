namespace InventoryManagement.Domain.Entities
{
    public class Producto : BaseEntity
    {
        public string NombreProducto { get; set; }
        public string NroLote { get; set; }
        public DateTime FecRegistro { get; set; } = DateTime.UtcNow;
        public decimal Costo { get; set; }
        public decimal PrecioVenta { get; set; }

        // Navigation
        public virtual ICollection<CompraDet> CompraDets { get; set; } = new List<CompraDet>();
        public virtual ICollection<VentaDet> VentaDets { get; set; } = new List<VentaDet>();
        public virtual ICollection<MovimientoDet> MovimientoDets { get; set; } = new List<MovimientoDet>();
    }
}
