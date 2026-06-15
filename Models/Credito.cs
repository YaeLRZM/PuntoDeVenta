using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Dapper.Contrib.Extensions; 

namespace MiPuntoDeVenta.Models
{
    [Table("CREDITOS")]
    internal class Credito
    {
        [Key] 
        public int ID { get; set; }
        public int CLIENTE_ID { get; set; }
        public int VENTA_ID { get; set; }
        public decimal MONTO_TOTAL { get; set; }
        public decimal SALDO_PENDIENTE { get; set; }
        public DateTime FECHA_CREACION { get; set; }
        public DateTime FECHA_LIMITE { get; set; }
        public string ESTATUS { get; set; }
    }
}
