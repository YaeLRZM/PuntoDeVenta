using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Dapper.Contrib.Extensions;

namespace MiPuntoDeVenta.Models
{
    [Table("ABONOCREDITOS")]
    internal class Abonocredito

    {
        [Key]
        public int ID { get; set; }
        public int CREDITO_ID { get; set; }
        public int CAJA_ID { get; set; }
        public decimal MONTO_ABONADO { get; set; }
        public DateTime FECHA { get; set; }
    }
}
