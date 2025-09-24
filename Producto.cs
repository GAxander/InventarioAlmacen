using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace InventarioAlmacen.Models
{
    public class Producto
    {
        [Key]
        public string Codigo { get; set; }

        [Required]
        [StringLength(200)]
        public string Descripcion { get; set; }

        [Required]
        [StringLength(100)]
        public string Familia { get; set; }

        [Required]
        [StringLength(50)]
        public string Linea { get; set; }  // Soplado / Llenado

        [Required]
        [StringLength(20)]
        public string TipoMedida { get; set; }  // Unidad / Kg

        [Required]
        [StringLength(50)]
        public string TipoProducto { get; set; }  // Insumo / SemiElaborado / Terminado

        public decimal StockAlmacen { get; set; }
        public decimal StockProduccion { get; set; }

        // Relaciones
        public ICollection<Movimiento> Movimientos { get; set; }
        public ICollection<DetalleProduccion> DetallesProduccion { get; set; }
    }
}
