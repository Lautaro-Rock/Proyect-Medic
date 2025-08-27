using Dominio;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Negocio
{
    public class NegocioReporte
    {
        public List<Reporte> ListaReporteSemanal(DateTime fechaSeleccionada)
        {
            AccesoDatos Datos = new AccesoDatos();
            List<Reporte> lista = new List<Reporte>();
            try
            {
                Datos.SetearProcedimiento("sp_ReporteSemanalMedic");
                Datos.SetearParametro("@FechaReferenciaSemanal", fechaSeleccionada);
                Datos.EjecutarLectura();

                while (Datos.Lector.Read())
                {
                    Reporte reporte = new Reporte();
                    reporte.Id = (int)Datos.Lector["Identificador"];
                    reporte.Paciente = (string)Datos.Lector["Paciente"];
                    reporte.Medico = (string)Datos.Lector["Medico"];
                    reporte.Especialidad = (string)Datos.Lector["Especialidad"];
                    reporte.Fecha = Datos.Lector["Turno"] != DBNull.Value ? (DateTime)Datos.Lector["Turno"] : (DateTime?)null;
                    reporte.Precio = Datos.Lector["Costo"] != DBNull.Value ? (decimal)Datos.Lector["Costo"] : 0;
                    reporte.Total = Datos.Lector["Acumulado"] != DBNull.Value ? (decimal)Datos.Lector["Acumulado"] : 0;

                    lista.Add(reporte);
                }
                return lista;
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        public List<Reporte> ListarReporteMensual(DateTime FechaSeleccionada)
        {
            AccesoDatos Datos = new AccesoDatos();
            List<Reporte> lista = new List<Reporte>();
            try
            {
                Datos.SetearProcedimiento("sp_ReporteMensual");
                Datos.SetearParametro("@FechaReferencia", FechaSeleccionada);
                Datos.EjecutarLectura();
                while (Datos.Lector.Read())
                {
                    Reporte reporte = new Reporte();
                    reporte.Id = (int)Datos.Lector["Identificador"];
                    reporte.Paciente = (string)Datos.Lector["Paciente"];
                    reporte.Medico = (string)Datos.Lector["Medico"];
                    reporte.Especialidad = (string)Datos.Lector["Especialidad"];
                    reporte.Fecha = Datos.Lector["Turno"] != DBNull.Value ? (DateTime)Datos.Lector["Turno"] : (DateTime?)null;
                    reporte.Precio = Datos.Lector["Costo"] != DBNull.Value ? (decimal)Datos.Lector["Costo"] : 0;
                    reporte.Total = Datos.Lector["Acumulado"] != DBNull.Value ? (decimal)Datos.Lector["Acumulado"] : 0;

                    lista.Add(reporte);
                }
                return lista;
            }
            catch (Exception ex)
            {

                throw ex;
            }

        }

        public List<Reporte> ListarReporteAnual(DateTime FechaSeleccionada)
        {
            AccesoDatos Datos = new AccesoDatos();
            List<Reporte> lista = new List<Reporte>();
            try
            {
                Datos.SetearProcedimiento("sp_ReporteAnual");
                Datos.SetearParametro("@FechaReferencia", FechaSeleccionada);
                Datos.EjecutarLectura();
                while (Datos.Lector.Read())
                {
                    Reporte reporte = new Reporte();
                    reporte.Id = (int)Datos.Lector["Identificador"];
                    reporte.Paciente = (string)Datos.Lector["Paciente"];
                    reporte.Medico = (string)Datos.Lector["Medico"];
                    reporte.Especialidad = (string)Datos.Lector["Especialidad"];
                    reporte.Fecha = Datos.Lector["Turno"] != DBNull.Value ? (DateTime)Datos.Lector["Turno"] : (DateTime?)null;
                    reporte.Precio = Datos.Lector["Costo"] != DBNull.Value ? (decimal)Datos.Lector["Costo"] : 0;
                    reporte.Total = Datos.Lector["Acumulado"] != DBNull.Value ? (decimal)Datos.Lector["Acumulado"] : 0;

                    lista.Add(reporte);
                }
                return lista;
            }
            catch (Exception ex)
            {

                throw ex;
            }

        }

        public List<Reporte> ListarReporteFiltrado(DateTime FechaSeleccionada)
        {
            AccesoDatos Datos = new AccesoDatos();
            List<Reporte> lista = new List<Reporte>();
            try
            {
                Datos.SetearProcedimiento("sp_FiltrarDia");
                Datos.SetearParametro("@FechaReferencia", FechaSeleccionada);
                Datos.EjecutarLectura();
                while (Datos.Lector.Read())

                {
                    Reporte reporte = new Reporte();
                    reporte.Id = (int)Datos.Lector["Identificador"];
                    reporte.Paciente = (string)Datos.Lector["Paciente"];
                    reporte.Medico = (string)Datos.Lector["Medico"];
                    reporte.Especialidad = (string)Datos.Lector["Especialidad"];
                    reporte.Fecha = Datos.Lector["Turno"] != DBNull.Value ? (DateTime)Datos.Lector["Turno"] : (DateTime?)null;
                    reporte.Precio = Datos.Lector["Costo"] != DBNull.Value ? (decimal)Datos.Lector["Costo"] : 0;
                    reporte.Total = Datos.Lector["Acumulado"] != DBNull.Value ? (decimal)Datos.Lector["Acumulado"] : 0;

                    lista.Add(reporte);
                }
                return lista;
            }
            catch (Exception ex)
            {

                throw ex;
            }

        }

    }

}
