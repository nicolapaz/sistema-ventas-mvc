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
    internal class PersistenciaVenta : IPersistenciaVenta
    {
        // Singleton
        private static PersistenciaVenta _Instancia = null;
        private PersistenciaVenta() { }
        public static PersistenciaVenta GetInstancia()
        {
            if (_Instancia == null)
                _Instancia = new PersistenciaVenta();
            return _Instancia;
        }
        public void Alta(Venta unaVenta, Empleado EmpleadoLogeado)
        {
            SqlConnection _Conexion = new SqlConnection(Conexion.Cnn(EmpleadoLogeado));

            SqlCommand _Comando = new SqlCommand("AltaVenta", _Conexion);
            _Comando.CommandType = CommandType.StoredProcedure;
            _Comando.Parameters.AddWithValue("@dir", unaVenta.Direccion);
            _Comando.Parameters.AddWithValue("@pre", unaVenta.Precio);
            _Comando.Parameters.AddWithValue("@ci", unaVenta.UnCliente.CI);

            SqlParameter _Retorno = new SqlParameter("@Retorno", SqlDbType.Int);
            _Retorno.Direction = ParameterDirection.ReturnValue;
            _Comando.Parameters.Add(_Retorno);

            SqlTransaction _MiTransaccion = null;
            try
            {
                _Conexion.Open();
                _MiTransaccion = _Conexion.BeginTransaction();
                _Comando.Transaction = _MiTransaccion;
                _Comando.ExecuteNonQuery();

                int _Afectados = Convert.ToInt32(_Retorno.Value);
                if (_Afectados == -1)
                    throw new Exception("Error: el Cliente no existe");
                else if (_Afectados == -2)
                    throw new Exception("Error no especificado al dar de alta la Venta");
                else if (_Afectados == -3)
                    throw new Exception("Error no especificado al actualizar Estado de la Venta");

                // Si todo ok - SP retorna el IDENT_CURRENT(_Afectados)
                foreach (Linea L in unaVenta.ListaL)
                    PersistenciaLinea.GetInstancia().AgregarLinea(_Afectados, L, _MiTransaccion);

                _MiTransaccion.Commit();
            }
            catch (Exception ex)
            {
                _MiTransaccion.Rollback();
                throw new Exception(ex.Message);
            }
            finally
            {
                _Conexion.Close();
            }
        }
        public List<Venta> ListarVentas(Empleado EmpleadoLogeado)
        {
            SqlConnection _Conexion = new SqlConnection(Conexion.Cnn(EmpleadoLogeado));

            SqlCommand _Comando = new SqlCommand("ListarVentas", _Conexion);
            _Comando.CommandType = CommandType.StoredProcedure;

            Venta _UnaVenta = null;
            List<Venta> _ListaV = new List<Venta>();

            try
            {
                _Conexion.Open();
                SqlDataReader _Lector = _Comando.ExecuteReader();

                if (_Lector.HasRows)
                {
                    while (_Lector.Read())
                    {
                        _UnaVenta = new Venta((int)_Lector["numVenta"], (DateTime)_Lector["fechaV"], (string)_Lector["dirEnvio"], (int)_Lector["precioTotal"], PersistenciaCliente.GetInstancia().Buscar((int)_Lector["cedulaC"], EmpleadoLogeado), PersistenciaLinea.GetInstancia().ListarLineas((int)_Lector["numVenta"], EmpleadoLogeado), PersistenciaVentaEstado.GetInstancia().ListarEstados((int)_Lector["numVenta"], EmpleadoLogeado));
                        _ListaV.Add(_UnaVenta);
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
            return _ListaV;
        }
        public void ActualizarEstado(Venta unaVenta, Empleado EmpleadoLogeado)
        {
            SqlConnection _Conexion = new SqlConnection(Conexion.Cnn(EmpleadoLogeado));

            SqlCommand _Comando = new SqlCommand("ActualizarEstado", _Conexion);
            _Comando.CommandType = CommandType.StoredProcedure;
            _Comando.Parameters.AddWithValue("@nroV", unaVenta.Numero);

            SqlParameter _Retorno = new SqlParameter("@Retorno", SqlDbType.Int);
            _Retorno.Direction = ParameterDirection.ReturnValue;
            _Comando.Parameters.Add(_Retorno);

            try
            {
                _Conexion.Open();
                _Comando.ExecuteNonQuery();

                int _Afectados = Convert.ToInt32(_Retorno.Value);
                if (_Afectados == -1)
                    throw new Exception("Error: la Venta no existe");
                else if (_Afectados == -2)
                    throw new Exception("Error: el estado de la Venta ya no puede ser actualizado");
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
    }
}
