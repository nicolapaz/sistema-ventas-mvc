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
    internal class PersistenciaCategoria : IPersistenciaCategoria
    {
        // Singleton
        private static PersistenciaCategoria _Instancia = null;
        private PersistenciaCategoria() { }
        public static PersistenciaCategoria GetInstancia()
        {
            if (_Instancia == null)
                _Instancia = new PersistenciaCategoria();
            return _Instancia;
        }
        public void Alta(Categoria unaCategoria, Empleado EmpleadoLogeado)
        {
            SqlConnection _Conexion = new SqlConnection(Conexion.Cnn(EmpleadoLogeado));

            SqlCommand _Comando = new SqlCommand("AltaCategoria", _Conexion);
            _Comando.CommandType = CommandType.StoredProcedure;
            _Comando.Parameters.AddWithValue("@codC", unaCategoria.Codigo);
            _Comando.Parameters.AddWithValue("@nomC", unaCategoria.Nombre);

            SqlParameter _Retorno = new SqlParameter("@Retorno", SqlDbType.Int);
            _Retorno.Direction = ParameterDirection.ReturnValue;
            _Comando.Parameters.Add(_Retorno);

            try
            {
                _Conexion.Open();
                _Comando.ExecuteNonQuery();

                int _Afectados = Convert.ToInt32(_Retorno.Value);
                if (_Afectados == -1)
                    throw new Exception("Error: la Categoria ya existe");
                else if (_Afectados == -2)
                    throw new Exception("Error no especificado al agregar Categoria");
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
        public void Modificar(Categoria unaCategoria, Empleado EmpleadoLogeado)
        {
            SqlConnection _Conexion = new SqlConnection(Conexion.Cnn(EmpleadoLogeado));

            SqlCommand _Comando = new SqlCommand("ModificarCategoria", _Conexion);
            _Comando.CommandType = CommandType.StoredProcedure;
            _Comando.Parameters.AddWithValue("@codC", unaCategoria.Codigo);
            _Comando.Parameters.AddWithValue("@nomC", unaCategoria.Nombre);

            SqlParameter _Retorno = new SqlParameter("@Retorno", SqlDbType.Int);
            _Retorno.Direction = ParameterDirection.ReturnValue;
            _Comando.Parameters.Add(_Retorno);

            try
            {
                _Conexion.Open();
                _Comando.ExecuteNonQuery();

                int _Afectados = Convert.ToInt32(_Retorno.Value);
                if (_Afectados == -1)
                    throw new Exception("Error: no existe la Categoria - No se modifica");
                else if (_Afectados == -2)
                    throw new Exception("Error no especificado al modificar Categoria");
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
        public void Baja(Categoria unaCategoria, Empleado EmpleadoLogeado)
        {
            SqlConnection _Conexion = new SqlConnection(Conexion.Cnn(EmpleadoLogeado));

            SqlCommand _Comando = new SqlCommand("BajaCategoria", _Conexion);
            _Comando.CommandType = CommandType.StoredProcedure;
            _Comando.Parameters.AddWithValue("@codC", unaCategoria.Codigo);

            SqlParameter _Retorno = new SqlParameter("@Retorno", SqlDbType.Int);
            _Retorno.Direction = ParameterDirection.ReturnValue;
            _Comando.Parameters.Add(_Retorno);

            try
            {
                _Conexion.Open();
                _Comando.ExecuteNonQuery();

                int _Afectados = Convert.ToInt32(_Retorno.Value);
                if (_Afectados == -1)
                    throw new Exception("Error: no existe la Categoria - No se elimina");
                else if (_Afectados == -2)
                    throw new Exception("Error no especificado al eliminar Categoria");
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
        public Categoria Buscar(string pCodigo, Empleado EmpleadoLogeado)
        {
            SqlConnection _Conexion = new SqlConnection(Conexion.Cnn(EmpleadoLogeado));
            Categoria _UnaCategoria = null;

            SqlCommand _Comando = new SqlCommand("BuscarCategoriaActivos", _Conexion);
            _Comando.CommandType = CommandType.StoredProcedure;
            _Comando.Parameters.AddWithValue("@codC", pCodigo);

            try
            {
                _Conexion.Open();
                SqlDataReader _Lector = _Comando.ExecuteReader();

                if (_Lector.HasRows)
                {
                    _Lector.Read();
                    _UnaCategoria = new Categoria(pCodigo, (string)_Lector["nombreCat"]);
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
            return _UnaCategoria;
        }
        public List<Categoria> Listar(Empleado EmpleadoLogeado)
        {
            SqlConnection _Conexion = new SqlConnection(Conexion.Cnn(EmpleadoLogeado));
            Categoria _UnaCategoria = null;
            List<Categoria> _ListaC = new List<Categoria>();

            SqlCommand _Comando = new SqlCommand("ListarCategorias", _Conexion);
            _Comando.CommandType = CommandType.StoredProcedure;

            try
            {
                _Conexion.Open();
                SqlDataReader _Lector = _Comando.ExecuteReader();

                if (_Lector.HasRows)
                {
                    while (_Lector.Read())
                    {
                        _UnaCategoria = new Categoria((string)_Lector["codigoCat"], (string)_Lector["nombreCat"]);
                        _ListaC.Add(_UnaCategoria);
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
        internal Categoria BuscarTodos(string pCodigo, Empleado EmpleadoLogeado)
        {
            SqlConnection _Conexion = new SqlConnection(Conexion.Cnn(EmpleadoLogeado));
            Categoria _UnaCategoria = null;

            SqlCommand _Comando = new SqlCommand("BuscarCategoriaTodos", _Conexion);
            _Comando.CommandType = CommandType.StoredProcedure;
            _Comando.Parameters.AddWithValue("@codC", pCodigo);

            try
            {
                _Conexion.Open();
                SqlDataReader _Lector = _Comando.ExecuteReader();

                if (_Lector.HasRows)
                {
                    _Lector.Read();
                    _UnaCategoria = new Categoria(pCodigo, (string)_Lector["nombreCat"]);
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
            return _UnaCategoria;
        }
    }
}