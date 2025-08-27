using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dominio
{
    public class Reporte
    {
        public int Id { get; set; }
        public string Paciente { get; set; }
        public string Medico { get; set; }
        public DateTime? Fecha { get; set; }
        public string Especialidad { get; set; }
        public decimal Precio { get; set; }
        public decimal Total { get; set; }  

    }
}
