namespace InventarioAlmacen.Models
{
    public class Produccion
    {
        public int ProduccionId { get; set; }
        public DateTime Fecha { get; set; } = DateTime.Now;
        public string TipoProceso { get; set; }
        public string Observacion { get; set; }

        // Navegación
        public ICollection<DetalleProduccion> DetallesProduccion { get; set; }
    }
}
