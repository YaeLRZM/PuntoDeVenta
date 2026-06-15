using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Dapper.Contrib.Extensions;

namespace MiPuntoDeVenta.Models
{
    [Table("DETALLE_DE_VENTAS")]
    internal class Detalleventa
    {
        [Key]
        public int ID { get; set; }
        public int VENTA_ID { get; set; }
        public int PRODUCTO_ID { get; set; }
        public int CANTIDAD { get; set; }
        public decimal PRECIOUNITARIO { get; set; }
        public decimal SUBTOTAL { get; set; }
    }
}
