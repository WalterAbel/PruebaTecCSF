namespace InventoryManagement.Domain.Entities
{
    public class CompraCab : BaseEntity
    {
        public DateTime FecRegistro { get; set; } = DateTime.UtcNow;
        public decimal SubTotal { get; set; }
        public decimal Igv { get; set; }
        public decimal Total { get; set; }

        // Navigation
        public virtual ICollection<CompraDet> CompraDets { get; set; } = new List<CompraDet>();
        public virtual ICollection<MovimientoCab> MovimientoCabs { get; set; } = new List<MovimientoCab>();
    }
}
