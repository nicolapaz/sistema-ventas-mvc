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
    internal class PersistenciaEstado : IPersistenciaEstado
    {
        // Singleton
        private static PersistenciaEstado _Instancia = null;
        private PersistenciaEstado() { }
        public static PersistenciaEstado GetInstancia()
        {
            if (_Instancia == null)
                _Instancia = new PersistenciaEstado();
            return _Instancia;
        }
        public Estado Buscar(int pCodigo, Empleado EmpleadoLogeado)
        {
            SqlConnection _Conexion = new SqlConnection(Conexion.Cnn(EmpleadoLogeado));
            Estado _UnEstado = null;

            SqlCommand _Comando = new SqlCommand("BuscarEstado", _Conexion);
            _Comando.CommandType = CommandType.StoredProcedure;
            _Comando.Parameters.AddWithValue("@codE", pCodigo);

            try
            {
                _Conexion.Open();
                SqlDataReader _Lector = _Comando.ExecuteReader();

                if (_Lector.HasRows)
                {
                    _Lector.Read();
                    _UnEstado = new Estado(pCodigo, (string)_Lector["estado"]);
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
            return _UnEstado;
        }
        public List<Estado> Listar(Empleado EmpleadoLogeado)
        {
            SqlConnection _Conexion = new SqlConnection(Conexion.Cnn(EmpleadoLogeado));
            Estado _UnEstado = null;
            List<Estado> _ListaE = new List<Estado>();

            SqlCommand _Comando = new SqlCommand("ListaEstados", _Conexion);
            _Comando.CommandType = CommandType.StoredProcedure;

            try
            {
                _Conexion.Open();
                SqlDataReader _Lector = _Comando.ExecuteReader();

                if (_Lector.HasRows)
                {
                    while (_Lector.Read())
                    {
                        _UnEstado = new Estado((int)_Lector["codEstado"], (string)_Lector["estado"]);
                        _ListaE.Add(_UnEstado);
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
            return _ListaE;
        }
    }
}
