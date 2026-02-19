namespace InventoryManagement.Domain.Entities
{
    public enum TipoMovimiento
    {
        Entrada = 1,
        Salida = 2
    }

    public class MovimientoCab : BaseEntity
    {
        public DateTime FecRegistro { get; set; } = DateTime.UtcNow;
        public TipoMovimiento IdTipoMovimiento { get; set; }
        public int IdDocumentoOrigen { get; set; } // Id_CompraCab o Id_VentaCab

        // Navigation
        public virtual ICollection<MovimientoDet> MovimientoDets { get; set; } = new List<MovimientoDet>();
    }
}
