using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Dapper.Contrib.Extensions; 

namespace MiPuntoDeVenta.Models
{
    [Table("PROVEEDORES")]
    internal class Proveedor
    {
        [Key]
        public int ID { get; set; }
        public string NOMBRE { get; set; }
        public string CONTACTO { get; set; }
        public string TELEFONO { get; set; }
        public string EMAIL { get; set; }
    }
}
