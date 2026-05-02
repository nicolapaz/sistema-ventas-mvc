using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EntidadesCompartidas;
using System.Data.SqlClient;
using System.Data;

namespace Persistencia
{
    internal class PersistenciaEmpleado : IPersistenciaEmpleado
    {
        // Singleton
        private static PersistenciaEmpleado _Instancia = null;
        private PersistenciaEmpleado() { }
        public static PersistenciaEmpleado GetInstancia()
        {
            if (_Instancia == null)
                _Instancia = new PersistenciaEmpleado();
            return _Instancia;
        }
        public Empleado Logueo(string pUsu, string pPass)
        {
            Empleado _UnEmpleado = null;
            SqlConnection _Conexion = new SqlConnection(Conexion.Cnn(_UnEmpleado));

            SqlCommand _Comando = new SqlCommand("Logueo", _Conexion);
            _Comando.CommandType = CommandType.StoredProcedure;
            _Comando.Parameters.AddWithValue("@usuE", pUsu);
            _Comando.Parameters.AddWithValue("@pass", pPass);

            try
            {
                _Conexion.Open();
                SqlDataReader _Lector = _Comando.ExecuteReader();
                if (_Lector.HasRows)
                {
                    _Lector.Read();
                    _UnEmpleado = new Empleado((string)_Lector["usuarioEmp"], (string)_Lector["nombreEmp"], (string)_Lector["contraEmp"]);
                }
                else
                    throw new Exception("Error - Usuario y/o contraseña inválidos");
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            finally
            {
                _Conexion.Close();
            }
            return _UnEmpleado;
        }
    }
}