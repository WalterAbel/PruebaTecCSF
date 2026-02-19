namespace InventoryManagement.Domain.Entities
{
    public class CompraDet : BaseEntity
    {
        public int IdCompraCab { get; set; }
        public int IdProducto { get; set; }
        public int Cantidad { get; set; }
        public decimal Precio { get; set; }
        public decimal SubTotal { get; set; }
        public decimal Igv { get; set; }
        public decimal Total { get; set; }

        // Navigation
        public virtual CompraCab CompraCab { get; set; }
        public virtual Producto Producto { get; set; }
    }
}
