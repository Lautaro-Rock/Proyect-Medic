using Dominio;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Negocio
{
    public class NegocioTratamiento
    {
        public void GenerarDiagnostico(Tratamiento tratamiento)
        {
            AccesoDatos datos = new AccesoDatos();

            try
            {
                datos.SetearProcedimiento("sp_DiagnosticoNET");
                datos.SetearParametro("@IdPaciente", tratamiento.idPaciente);
                datos.SetearParametro("@FechaConsulta", tratamiento.FechaConsulta);
                datos.SetearParametro("@Diagnostico", tratamiento.Diagnostico);
                datos.SetearParametro("@Tratamiento", tratamiento.TratamientoMedico);
                datos.EjecutarAccion();
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        public List<Tratamiento> ListarDiagnosticos()
        {
            AccesoDatos datos = new AccesoDatos();
            List<Tratamiento> lista = new List<Tratamiento>();
            try
            {
                datos.SetearConsulta("SELECT * FROM Vw_ReporteNet;");
                datos.EjecutarLectura();
                while (datos.Lector.Read())
                {
                    Tratamiento tratamiento = new Tratamiento();
                    tratamiento.IdHistorial = (int)datos.Lector["Identificador"];
                    tratamiento.Paciente = (string)datos.Lector["Nombre"];
                    tratamiento.FechaConsulta = datos.Lector["FechaConsulta"] != DBNull.Value ? (DateTime?)datos.Lector["FechaConsulta"] : null;
                    tratamiento.Diagnostico = (string)datos.Lector["Diagnostico"];
                    tratamiento.TratamientoMedico = (string)datos.Lector["Tratamiento"];
                    lista.Add(tratamiento);
                }
                return lista;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                datos.CerrarConexion();
            }
        }

        public void EditarDiagnostico(Tratamiento tratamiento)
        {
            AccesoDatos datos = new AccesoDatos();
            try
            {
                datos.SetearProcedimiento("sp_DiagnosticoEditNET");
                datos.SetearParametro("@IdHistorial", tratamiento.idPaciente);
                datos.SetearParametro("@FechaConsulta", tratamiento.FechaConsulta);
                datos.SetearParametro("@Diagnostico", tratamiento.Diagnostico);
                datos.SetearParametro("@Tratamiento", tratamiento.TratamientoMedico);
                datos.EjecutarAccion();
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                datos.CerrarConexion();
            }
        }

    }
}
