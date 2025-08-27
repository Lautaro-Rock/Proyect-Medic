using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dominio
{
    public class Turno
    {
        public int Identificador { get; set; }
        public int IdPaciente { get; set; }
        public int IdMedico { get; set; }
        public DateTime? Fecha { get; set; }
        public bool Estado { get; set; }
        public string Paciente { get; set; }
        public string Medico { get; set; }
        public string Especialidad { get; set; }
        public decimal Precio { get; set; }

    }
}
