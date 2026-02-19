namespace InventoryManagement.Domain.Entities
{
    public class MovimientoDet : BaseEntity
    {
        public int IdMovimientoCab { get; set; }
        public int IdProducto { get; set; }
        public int Cantidad { get; set; }

        // Navigation
        public virtual MovimientoCab MovimientoCab { get; set; }
        public virtual Producto Producto { get; set; }
    }
}
