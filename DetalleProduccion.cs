namespace InventarioAlmacen.Models
{
    public class DetalleProduccion
    {
        public int DetalleProduccionId { get; set; }
        public int ProduccionId { get; set; }
        public string Codigo { get; set; }
        public string TipoDetalle { get; set; }
        public decimal Cantidad { get; set; }

        // Navegación
        public Produccion Produccion { get; set; }
        public Producto Producto { get; set; }
    }
}
