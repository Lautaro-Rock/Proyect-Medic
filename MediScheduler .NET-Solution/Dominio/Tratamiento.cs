using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dominio
{
    public class Tratamiento
    {
        public int IdHistorial { get; set; }
        public int idPaciente { get; set; }

        public string Paciente { get; set; }
        public DateTime? FechaConsulta { get; set; }
        public string Diagnostico { get; set; }
        public string TratamientoMedico { get; set; }
    }
}
