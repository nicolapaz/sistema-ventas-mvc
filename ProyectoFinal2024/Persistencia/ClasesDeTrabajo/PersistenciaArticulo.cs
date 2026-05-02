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
    internal class PersistenciaArticulo : IPersistenciaArticulo
    {
        // Singleton
        private static PersistenciaArticulo _Instancia = null;
        private PersistenciaArticulo() { }
        public static PersistenciaArticulo GetInstancia()
        {
            if (_Instancia == null)
                _Instancia = new PersistenciaArticulo();
            return _Instancia;
        }
        public void Alta(Articulo unArticulo, Empleado EmpleadoLogeado)
        {
            SqlConnection _Conexion = new SqlConnection(Conexion.Cnn(EmpleadoLogeado));

            SqlCommand _Comando = new SqlCommand("AltaArticulo", _Conexion);
            _Comando.CommandType = CommandType.StoredProcedure;
            _Comando.Parameters.AddWithValue("@codA", unArticulo.Codigo);
            _Comando.Parameters.AddWithValue("@nomA", unArticulo.Nombre);
            _Comando.Parameters.AddWithValue("@pre", unArticulo.Precio);
            _Comando.Parameters.AddWithValue("@tp", unArticulo.TipoPresentacion);
            _Comando.Parameters.AddWithValue("@tam", unArticulo.Tamaño);
            _Comando.Parameters.AddWithValue("@fVenc", unArticulo.FechaVenc);
            _Comando.Parameters.AddWithValue("@codC", unArticulo.UnaCategoria.Codigo);

            SqlParameter _Retorno = new SqlParameter("@Retorno", SqlDbType.Int);
            _Retorno.Direction = ParameterDirection.ReturnValue;
            _Comando.Parameters.Add(_Retorno);

            try
            {
                _Conexion.Open();
                _Comando.ExecuteNonQuery();

                int _Afectados = Convert.ToInt32(_Retorno.Value);
                if (_Afectados == -1)
                    throw new Exception("Error: la Categoria ingresada no existe");
                else if (_Afectados == -2)
                    throw new Exception("Error: el Articulo ya existe");
                else if (_Afectados == -3)
                    throw new Exception("Error no especificado al agregar Artículo");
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
        public void Modificar(Articulo unArticulo, Empleado EmpleadoLogeado)
        {
            SqlConnection _Conexion = new SqlConnection(Conexion.Cnn(EmpleadoLogeado));

            SqlCommand _Comando = new SqlCommand("ModificarArticulo", _Conexion);
            _Comando.CommandType = CommandType.StoredProcedure;
            _Comando.Parameters.AddWithValue("@codA", unArticulo.Codigo);
            _Comando.Parameters.AddWithValue("@nomA", unArticulo.Nombre);
            _Comando.Parameters.AddWithValue("@pre", unArticulo.Precio);
            _Comando.Parameters.AddWithValue("@tp", unArticulo.TipoPresentacion);
            _Comando.Parameters.AddWithValue("@tam", unArticulo.Tamaño);
            _Comando.Parameters.AddWithValue("@fVenc", unArticulo.FechaVenc);
            _Comando.Parameters.AddWithValue("@codC", unArticulo.UnaCategoria.Codigo);

            SqlParameter _Retorno = new SqlParameter("@Retorno", SqlDbType.Int);
            _Retorno.Direction = ParameterDirection.ReturnValue;
            _Comando.Parameters.Add(_Retorno);

            try
            {
                _Conexion.Open();
                _Comando.ExecuteNonQuery();

                int _Afectados = Convert.ToInt32(_Retorno.Value);
                if (_Afectados == -1)
                    throw new Exception("Error: no existe la Categoria ingresada - No se modifica");
                else if (_Afectados == -2)
                    throw new Exception("Error: no existe el Artículo - No se modifica");
                else if (_Afectados == -3)
                    throw new Exception("Error no especificado al modificar Artículo");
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
        public void Baja(Articulo unArticulo, Empleado EmpleadoLogeado)
        {
            SqlConnection _Conexion = new SqlConnection(Conexion.Cnn(EmpleadoLogeado));

            SqlCommand _Comando = new SqlCommand("BajaArticulo", _Conexion);
            _Comando.CommandType = CommandType.StoredProcedure;
            _Comando.Parameters.AddWithValue("@codA", unArticulo.Codigo);

            SqlParameter _Retorno = new SqlParameter("@Retorno", SqlDbType.Int);
            _Retorno.Direction = ParameterDirection.ReturnValue;
            _Comando.Parameters.Add(_Retorno);

            try
            {
                _Conexion.Open();
                _Comando.ExecuteNonQuery();

                int _Afectados = Convert.ToInt32(_Retorno.Value);
                if (_Afectados == -1)
                    throw new Exception("Error: no existe el Artículo - No se elimina");
                else if (_Afectados == -2)
                    throw new Exception("Error no especificado al eliminar Artículo");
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
        public Articulo Buscar(string pCodigo, Empleado EmpleadoLogeado)
        {
            SqlConnection _Conexion = new SqlConnection(Conexion.Cnn(EmpleadoLogeado));
            Articulo _UnArticulo = null;

            SqlCommand _Comando = new SqlCommand("BuscarArticuloActivo", _Conexion);
            _Comando.CommandType = CommandType.StoredProcedure;
            _Comando.Parameters.AddWithValue("@codA", pCodigo);

            try
            {
                _Conexion.Open();
                SqlDataReader _Lector = _Comando.ExecuteReader();

                if (_Lector.HasRows)
                {
                    _Lector.Read();
                    _UnArticulo = new Articulo(pCodigo, (string)_Lector["nombreArt"], (int)_Lector["precio"], (string)_Lector["tipoPresentacion"], (int)_Lector["tamaño"], (DateTime)_Lector["fechaVenc"], PersistenciaCategoria.GetInstancia().Buscar((string)_Lector["codCategoria"], EmpleadoLogeado));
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
            return _UnArticulo;
        }
        public List<Articulo> Listar(Empleado EmpleadoLogeado)
        {
            SqlConnection _Conexion = new SqlConnection(Conexion.Cnn(EmpleadoLogeado));
            Articulo _UnArticulo = null;
            List<Articulo> _ListaA = new List<Articulo>();

            SqlCommand _Comando = new SqlCommand("ListarArticulos", _Conexion);
            _Comando.CommandType = CommandType.StoredProcedure;

            try
            {
                _Conexion.Open();
                SqlDataReader _Lector = _Comando.ExecuteReader();

                if (_Lector.HasRows)
                {
                    while (_Lector.Read())
                    {
                        _UnArticulo = new Articulo((string)_Lector["codigoArt"], (string)_Lector["nombreArt"], (int)_Lector["precio"], (string)_Lector["tipoPresentacion"], (int)_Lector["tamaño"], (DateTime)_Lector["fechaVenc"], PersistenciaCategoria.GetInstancia().BuscarTodos((string)_Lector["codCategoria"], EmpleadoLogeado));
                        _ListaA.Add(_UnArticulo);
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
            return _ListaA;
        }
        internal Articulo BuscarTodos(string pCodigo, Empleado EmpleadoLogeado)
        {
            SqlConnection _Conexion = new SqlConnection(Conexion.Cnn(EmpleadoLogeado));
            Articulo _UnArticulo = null;

            SqlCommand _Comando = new SqlCommand("BuscarArticuloTodos", _Conexion);
            _Comando.CommandType = CommandType.StoredProcedure;
            _Comando.Parameters.AddWithValue("@codA", pCodigo);

            try
            {
                _Conexion.Open();
                SqlDataReader _Lector = _Comando.ExecuteReader();

                if (_Lector.HasRows)
                {
                    _Lector.Read();
                    _UnArticulo = new Articulo(pCodigo, (string)_Lector["nombreArt"], (int)_Lector["precio"], (string)_Lector["tipoPresentacion"], (int)_Lector["tamaño"], (DateTime)_Lector["fechaVenc"], PersistenciaCategoria.GetInstancia().Buscar((string)_Lector["codCategoria"], EmpleadoLogeado));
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
            return _UnArticulo;
        }
    }
}
