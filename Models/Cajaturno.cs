using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Dapper.Contrib.Extensions;

namespace MiPuntoDeVenta.Models
{
    [Table("CAJATURNOS")]
    internal class Cajaturno
    {
        [Key]
        public int ID { get; set; }
        public int USUARIO_ID { get; set; }
        public DateTime FECHAAPERTURA { get; set; }
        public DateTime FECHACIERRE { get; set; }
        public decimal MONTOINICIAL { get; set; }
        public decimal MONTOVENTASEFECTIVO { get; set; }
        public decimal MONTOFINAL { get; set; }
        public decimal MONTO_TEORICO { get; set; }
        public Boolean ESTADO { get; set; }
    }
}
