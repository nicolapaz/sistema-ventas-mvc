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
    internal class PersistenciaCliente : IPersistenciaCliente
    {
        // Singleton
        private static PersistenciaCliente _Instancia = null;
        private PersistenciaCliente() { }
        public static PersistenciaCliente GetInstancia()
        {
            if (_Instancia == null)
                _Instancia = new PersistenciaCliente();
            return _Instancia;
        }

        public void Alta(Cliente unCliente, Empleado EmpleadoLogeado)
        {
            SqlConnection _Conexion = new SqlConnection(Conexion.Cnn(EmpleadoLogeado));

            SqlCommand _Comando = new SqlCommand("AltaCliente", _Conexion);
            _Comando.CommandType = CommandType.StoredProcedure;
            _Comando.Parameters.AddWithValue("@ci", unCliente.CI);
            _Comando.Parameters.AddWithValue("@nomC", unCliente.Nombre);
            _Comando.Parameters.AddWithValue("@tc", unCliente.NumTC);
            _Comando.Parameters.AddWithValue("@tel", unCliente.Tel);

            SqlParameter _Retorno = new SqlParameter("@Retorno", SqlDbType.Int);
            _Retorno.Direction = ParameterDirection.ReturnValue;
            _Comando.Parameters.Add(_Retorno);

            try
            {
                _Conexion.Open();
                _Comando.ExecuteNonQuery();

                int _Afectados = Convert.ToInt32(_Retorno.Value);
                if (_Afectados == -1)
                    throw new Exception("Error: el Cliente ya existe");
                else if (_Afectados == -2)
                    throw new Exception("Error no especificado al agregar Cliente");
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            finally
            {
                _Conexion.Close();
            }
        }
        public void Modificar(Cliente unCliente, Empleado EmpleadoLogeado)
        {
            SqlConnection _Conexion = new SqlConnection(Conexion.Cnn(EmpleadoLogeado));

            SqlCommand _Comando = new SqlCommand("ModificarCliente", _Conexion);
            _Comando.CommandType = CommandType.StoredProcedure;
            _Comando.Parameters.AddWithValue("@ci", unCliente.CI);
            _Comando.Parameters.AddWithValue("@nomC", unCliente.Nombre);
            _Comando.Parameters.AddWithValue("@tc", unCliente.NumTC);
            _Comando.Parameters.AddWithValue("@tel", unCliente.Tel);

            SqlParameter _Retorno = new SqlParameter("@Retorno", SqlDbType.Int);
            _Retorno.Direction = ParameterDirection.ReturnValue;
            _Comando.Parameters.Add(_Retorno);

            try
            {
                _Conexion.Open();
                _Comando.ExecuteNonQuery();

                int _Afectados = Convert.ToInt32(_Retorno.Value);
                if (_Afectados == -1)
                    throw new Exception("Error: no existe el Cliente - No se modifica");
                else if (_Afectados == -2)
                    throw new Exception("Error no especificado al modificar Cliente");
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                _Conexion.Close();
            }
        }
        public Cliente Buscar(int pCI, Empleado EmpleadoLogeado)
        {
            SqlConnection _Conexion = new SqlConnection(Conexion.Cnn(EmpleadoLogeado));
            Cliente _UnCliente = null;

            SqlCommand _Comando = new SqlCommand("BuscarCliente", _Conexion);
            _Comando.CommandType = CommandType.StoredProcedure;
            _Comando.Parameters.AddWithValue("@ci", pCI);

            try
            {
                _Conexion.Open();
                SqlDataReader _Lector = _Comando.ExecuteReader();

                if (_Lector.HasRows)
                {
                    _Lector.Read();
                    _UnCliente = new Cliente(pCI, (string)_Lector["nomCliente"], (Int64)_Lector["numTarjeta"], (string)_Lector["telCliente"]);
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            finally
            {
                _Conexion.Close();
            }
            return _UnCliente;
        }
        public List<Cliente> Listar(Empleado EmpleadoLogeado)
        {
            SqlConnection _Conexion = new SqlConnection(Conexion.Cnn(EmpleadoLogeado));
            Cliente _UnCliente = null;
            List<Cliente> _ListaC = new List<Cliente>();

            SqlCommand _Comando = new SqlCommand("ListarClientes", _Conexion);
            _Comando.CommandType = CommandType.StoredProcedure;

            try
            {
                _Conexion.Open();
                SqlDataReader _Lector = _Comando.ExecuteReader();

                if (_Lector.HasRows)
                {
                    while (_Lector.Read())
                    {
                        _UnCliente = new Cliente((int)_Lector["CICliente"], (string)_Lector["nomCliente"], (Int64)_Lector["numTarjeta"], (string)_Lector["telCliente"]);
                        _ListaC.Add(_UnCliente);
                    }
                }
                _Lector.Close();
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            finally
            {
                _Conexion.Close();
            }
            return _ListaC;
        }
    }
}
