namespace InventoryManagement.Domain.Entities
{
    public class VentaCab : BaseEntity
    {
        public DateTime FecRegistro { get; set; } = DateTime.UtcNow;
        public decimal SubTotal { get; set; }
        public decimal Igv { get; set; }
        public decimal Total { get; set; }

        // Navigation
        public virtual ICollection<VentaDet> VentaDets { get; set; } = new List<VentaDet>();
        public virtual ICollection<MovimientoCab> MovimientoCabs { get; set; } = new List<MovimientoCab>();
    }
}
