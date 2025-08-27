using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Negocio
{
    public class NegocioUsuario
    {
        public bool IniciarSesion(string correo, string passaword)
        {
			AccesoDatos accesoDatos = new AccesoDatos();
            try
			{
                accesoDatos.SetearProcedimiento("sp_LogearUser");
                accesoDatos.SetearParametro("@Correo", correo);
                accesoDatos.SetearParametro("@Password", passaword);
                accesoDatos.EjecutarLectura();

                if (accesoDatos.Lector.Read())
                {
                    int resultado=(int)accesoDatos.Lector["LoginExitoso"];
                    return resultado == 1;
                }
                return false;
            }
			catch (Exception ex)
			{
				throw ex;
			}
        }
    }
}
