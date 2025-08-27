using Dominio;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Negocio
{
    public class NegocioMedico
    {
        public void AgregarMedico(Medico NewMedico)
        {
            AccesoDatos AccesoDatos = new AccesoDatos();

            try
            {
                AccesoDatos.SetearProcedimiento("sp_NuevoMedico");
                AccesoDatos.SetearParametro("@Nombre", NewMedico.Nombre);
                AccesoDatos.SetearParametro("@Apellido", NewMedico.Apellido);
                AccesoDatos.SetearParametro("@Matricula", NewMedico.Matricula);
                AccesoDatos.SetearParametro("@Especialidad", NewMedico.Especialidad);
                AccesoDatos.EjecutarAccion();
            }
            catch (Exception ex)
            {

                throw ex;
            }
            finally
            {
                AccesoDatos.CerrarConexion();
            }
        }

        public List<Medico> ListarMedicos()
        {
            AccesoDatos AccesoDatos = new AccesoDatos();
            List<Medico> Lista = new List<Medico>();

            try
            {
                AccesoDatos.SetearConsulta("SELECT * FROM Vw_ListarMedicoNET;");
                AccesoDatos.EjecutarLectura();
                while (AccesoDatos.Lector.Read())
                {
                    Medico medico = new Medico();
                    medico.Id = (int)AccesoDatos.Lector["Identificador"];
                    medico.Nombre = (string)AccesoDatos.Lector["Nombre"];
                    medico.Apellido = (string)AccesoDatos.Lector["Apellido"];
                    medico.Matricula = (string)AccesoDatos.Lector["Matricula"];
                    medico.Especialidad = (string)AccesoDatos.Lector["Especialidad"];

                    Lista.Add(medico);
                }
                return Lista;
            }
            catch (Exception)
            {

                throw;
            }
        }


        public void EliminarMedico(int idMedico)
        {
            AccesoDatos AccesoDatos = new AccesoDatos();
            try
            {
                AccesoDatos.SetearProcedimiento("sp_EliminarMedico");
                AccesoDatos.SetearParametro("@idMedico", idMedico);
                AccesoDatos.EjecutarAccion();
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

    

    public string ListarMedicosPorEspecialidad( int IdEspecialidadFiltrada)
        {
            AccesoDatos AccesoDatos = new AccesoDatos();

            try
            {
                AccesoDatos.SetearProcedimiento("sp_FiltrarMedicosPorEspecialidad");
                AccesoDatos.SetearParametro("@IdEspecialidad", IdEspecialidadFiltrada);
                AccesoDatos.EjecutarLectura();
                if (AccesoDatos.Lector.Read())
                {
                    return(string)AccesoDatos.Lector["Nombre"];
                }
                else
                {
                 return null;
                }

            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        public List<Medico>ListarMedicosPorNombre(string medicosEspecialidados)
        {
            AccesoDatos AccesoDatos = new AccesoDatos();
            List<Medico> Lista = new List<Medico>();
            try
            {
                AccesoDatos.SetearProcedimiento("sp_MedicosEspecializados");
                AccesoDatos.SetearParametro("@NombreEspecialidad", medicosEspecialidados);
                AccesoDatos.EjecutarLectura();
                while (AccesoDatos.Lector.Read())
                {
                    Medico medico = new Medico();
                    medico.Id = (int)AccesoDatos.Lector["idMedico"];
                    medico.Nombre = (string)AccesoDatos.Lector["Nombre"];
                    medico.Apellido = (string)AccesoDatos.Lector["Apellido"];
                    medico.Matricula = (string)AccesoDatos.Lector["Matricula"];
                    medico.Especialidad = (string)AccesoDatos.Lector["Especialidad"];
                    Lista.Add(medico);
                }
                return Lista;
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        public void EditarMedicos(Medico Medico)
        {
            AccesoDatos Datos = new AccesoDatos();
            try
            {
                Datos.SetearProcedimiento("sp_EditarMedicoList");
                Datos.SetearParametro("@IdMedico", Medico.Id);
                Datos.SetearParametro("@Nombre", string.IsNullOrWhiteSpace(Medico.Nombre) ? (object)DBNull.Value : Medico.Nombre);
                Datos.SetearParametro("@Apellido", string.IsNullOrWhiteSpace(Medico.Apellido) ? (object)DBNull.Value : Medico.Apellido);
                Datos.SetearParametro("@Matricula", string.IsNullOrWhiteSpace(Medico.Matricula) ? (object)DBNull.Value : Medico.Matricula);
                Datos.SetearParametro("@Especialidad", string.IsNullOrWhiteSpace(Medico.Especialidad) ? (object)DBNull.Value : Medico.Especialidad);
                Datos.EjecutarAccion();
            }
            catch (Exception ex) 
            {
                throw ex;
            }
        }

    }
}

