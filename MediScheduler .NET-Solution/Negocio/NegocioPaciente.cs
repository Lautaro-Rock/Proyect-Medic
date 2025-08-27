using Dominio;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Negocio
{
    public class NegocioPaciente
    {
        public void AgregarPaciente(Paciente Paciente)
        {
			AccesoDatos Datos = new AccesoDatos();

            try
			{
                Datos.SetearProcedimiento("sp_CreateNewPaciente");
                Datos.SetearParametro("@Nombre", Paciente.Nombre);
                Datos.SetearParametro("@Apellido", Paciente.Apellido);
                Datos.SetearParametro("@Telefono", Paciente.Telefono);
                Datos.SetearParametro("@DNI", Paciente.DNI);
                Datos.SetearParametro("@Direccion", Paciente.Direccion);
                Datos.SetearParametro("@FechaNacimiento", Paciente.FechaNacimiento);
                Datos.SetearParametro("@Activo", true);
                Datos.EjecutarAccion();

            }
			catch (Exception ex)
			{

				throw ex;
			}
        }

        public List<Paciente> ListarPacientes()
        {
            AccesoDatos Datos = new AccesoDatos();
            List<Paciente> lista = new List<Paciente>();
            try
            {
                Datos.SetearConsulta("SELECT * FROM Vw_ListarPacientesNET");
                Datos.EjecutarLectura();
                while (Datos.Lector.Read())
                {
                    Paciente aux = new Paciente();
                    aux.Id = (int)Datos.Lector["Identificador"];
                    aux.Nombre = (string)Datos.Lector["Nombre"];
                    aux.Apellido = (string)Datos.Lector["Apellido"];
                    aux.Telefono = (string)Datos.Lector["Telefono"];
                    aux.DNI = (string)Datos.Lector["Dni"];
                    aux.Direccion = (string)Datos.Lector["Direccion"];
                    aux.FechaNacimiento = Datos.Lector["Nacimiento"] != DBNull.Value ? (DateTime?)Datos.Lector["Nacimiento"] : null;
                    aux.Activo = Datos.Lector["Activo"] != DBNull.Value ? (bool)Datos.Lector["Activo"] : false;
                    if (aux.Activo==true)
                    {
                        lista.Add(aux);
                    }
                }
                return lista;
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        public void InabilitarPaciente(int idPaciente)
        {
            AccesoDatos Datos = new AccesoDatos();

            try
            {
                Datos.SetearProcedimiento("sp_InabilitarPaciente");
                Datos.SetearParametro("@IdPaciente",idPaciente);
                Datos.EjecutarAccion();
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        public void ModificarPaciente(Paciente Paciente)
        {
            AccesoDatos Datos = new AccesoDatos();
            try
            {
                Datos.SetearProcedimiento("sp_EditPaciente");
                Datos.SetearParametro("@IdPaciente", Paciente.Id);
                Datos.SetearParametro("@Nombre", string.IsNullOrWhiteSpace(Paciente.Nombre) ? (object)DBNull.Value : Paciente.Nombre);
                Datos.SetearParametro("@Apellido", string.IsNullOrWhiteSpace(Paciente.Apellido) ? (object)DBNull.Value : Paciente.Apellido);
                Datos.SetearParametro("@Telefono", string.IsNullOrWhiteSpace(Paciente.Telefono) ? (object)DBNull.Value : Paciente.Telefono);
                Datos.SetearParametro("@Dni", string.IsNullOrWhiteSpace(Paciente.DNI) ? (object)DBNull.Value : Paciente.DNI);
                Datos.SetearParametro("@Direccion", string.IsNullOrWhiteSpace(Paciente.Direccion) ? (object)DBNull.Value : Paciente.Direccion);
                Datos.SetearParametro("@Nacimiento", Paciente.FechaNacimiento.HasValue ? (object)Paciente.FechaNacimiento.Value : DBNull.Value);
                Datos.EjecutarAccion();
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
    }
}
