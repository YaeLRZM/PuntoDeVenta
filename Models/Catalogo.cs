using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using Dapper.Contrib.Extensions;

namespace MiPuntoDeVenta.Models
{
    [Table("CATALOGOS")]
    internal class Catalogo
    {
        [Key] 
        public int ID { get; set; }
        public string CLAVE { get; set; }
        public string DESCRIPCION { get; set; }
    }
}
