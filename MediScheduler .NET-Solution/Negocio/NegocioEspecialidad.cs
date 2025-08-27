using Dominio;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Negocio
{
    public class NegocioEspecialidad
    {
        public void AgregarEspecialidad(Especialidad Especialidad)
        {
            AccesoDatos Datos = new AccesoDatos();
            try
            {
                Datos.SetearProcedimiento("sp_NewEspecialidad");
                Datos.SetearParametro("@Nombre", Especialidad.Nombre);
                Datos.SetearParametro("@Descripcion", Especialidad.Descripcion);
                Datos.SetearParametro("@Estado", Especialidad.Activo);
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

        public List<Especialidad> ListarEspecialidad()
        {
            AccesoDatos Datos = new AccesoDatos();
            List<Especialidad> lista = new List<Especialidad>();
            try
            {
                Datos.SetearConsulta("SELECT * FROM Vw_EspecialidadesMedicas;");
                Datos.EjecutarLectura();
                while (Datos.Lector.Read())
                {
                    Especialidad especialidad = new Especialidad();
                    especialidad.IdEspecialidad = (int)Datos.Lector["Identificador"];
                    especialidad.Nombre = (string)Datos.Lector["Especialidad"];
                    especialidad.Descripcion = (string)Datos.Lector["Informacion"];
                    especialidad.Activo = Datos.Lector["Activa"] != DBNull.Value ? (bool)Datos.Lector["Activa"] : false;
                    if (especialidad.Activo == true)
                    {
                        lista.Add(especialidad);
                    }

                }
                return lista;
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



        public string EspecialidadBuscar(int idFiltro)
        {
            AccesoDatos Datos = new AccesoDatos();

            try
            {
                Datos.SetearProcedimiento("sp_FiltrarEspecialidad");
                Datos.SetearParametro("@IdEspecialidad", idFiltro);
                Datos.EjecutarLectura();
                if (Datos.Lector.Read())
                {
                    return (string)Datos.Lector["Nombre"];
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

        public void EliminarEspecialidad(int id)
        {
            AccesoDatos Datos = new AccesoDatos();
            try
            {
                Datos.SetearProcedimiento("sp_InabilitarEspecialidad");
                Datos.SetearParametro("@IdEspecialidad", id);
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

        public void ModificarEspecialidad(Especialidad especialidad)
        {
            AccesoDatos Datos = new AccesoDatos();
            try
            {
                Datos.SetearProcedimiento("sp_EditEspecialidad");
                Datos.SetearParametro("@IdEspecialidad", especialidad.IdEspecialidad);
                Datos.SetearParametro("@Nombre", string.IsNullOrWhiteSpace(especialidad.Nombre)?(object)DBNull.Value:especialidad.Nombre);
                Datos.SetearParametro("@Descripcion", string.IsNullOrWhiteSpace(especialidad.Descripcion)?(object)DBNull.Value:especialidad.Descripcion);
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
    }
}

