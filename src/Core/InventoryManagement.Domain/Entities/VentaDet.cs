namespace InventoryManagement.Domain.Entities
{
    public class VentaDet : BaseEntity
    {
        public int IdVentaCab { get; set; }
        public int IdProducto { get; set; }
        public int Cantidad { get; set; }
        public decimal Precio { get; set; }
        public decimal SubTotal { get; set; }
        public decimal Igv { get; set; }
        public decimal Total { get; set; }

        // Navigation
        public virtual VentaCab VentaCab { get; set; }
        public virtual Producto Producto { get; set; }
    }
}
