using Dominio;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Negocio
{
    public class NegocioTurno
    {
        public void AgregarTurno(Turno turno)
        {
			AccesoDatos Datos = new AccesoDatos();
            try
			{
                Datos.SetearProcedimiento("sp_NewTurnoNet");
                Datos.SetearParametro("@IdPaciente", turno.IdPaciente);
                Datos.SetearParametro("@IdMedico", turno.IdMedico);
                Datos.SetearParametro("@Fecha", turno.Fecha);
                Datos.SetearParametro("@Estado", turno.Estado);
                Datos.SetearParametro("@Precio", turno.Precio);
                Datos.EjecutarAccion();

            }
			catch (Exception ex)
			{

				throw ex;
            }
            finally
            {
                Datos.CerrarConexion();
            }
        }

        public List<Turno> ListarTurnos()
        {
            AccesoDatos Datos = new AccesoDatos();
            List<Turno> lista = new List<Turno>();
            try
            {
                Datos.SetearConsulta("SELECT * FROM Vw_ListarTurnos;");
                Datos.EjecutarLectura();
                while (Datos.Lector.Read())
                {
                    Turno turno = new Turno();
                    turno.Identificador = (int)Datos.Lector["Identificador"];
                    turno.Paciente = (string)Datos.Lector["Paciente"];
                    turno.Medico = (string)Datos.Lector["Medico"];
                    turno.Fecha = Datos.Lector["Turno"] != DBNull.Value ? (DateTime?)Datos.Lector["Turno"] : null;
                    turno.Estado = (bool)Datos.Lector["Estado"];
                    turno.Especialidad = (string)Datos.Lector["Especialidad"];
                    turno.Precio = Datos.Lector["Costo"] != DBNull.Value ?(decimal)Datos.Lector["Costo"]: 0;
                    lista.Add(turno);
                }
                return lista;
            }
            finally
            {
                Datos.CerrarConexion();
            }
        }

        public void EditarTurno(Turno turno)
        {
            AccesoDatos Datos = new AccesoDatos();
            try
            {
                Datos.SetearProcedimiento("sp_EditarTurno");
                Datos.SetearParametro("@IdTurno", turno.Identificador);
                Datos.SetearParametro("@IdMedico", turno.IdMedico);
                Datos.SetearParametro("@FechaHorario", turno.Fecha);
                Datos.EjecutarAccion();
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                Datos.CerrarConexion();
            }
        }

        public void CerrarTurno(int turno)
        {
            AccesoDatos Datos = new AccesoDatos();
            try
            {
                Datos.SetearProcedimiento("sp_CerrarTurno");
                Datos.SetearParametro("@idTurno", turno);
                Datos.EjecutarAccion();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

    }
}