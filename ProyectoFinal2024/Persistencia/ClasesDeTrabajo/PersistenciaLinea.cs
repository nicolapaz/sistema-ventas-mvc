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
    internal class PersistenciaLinea
    {
        // Singleton
        private static PersistenciaLinea _Instancia = null;
        private PersistenciaLinea() { }
        public static PersistenciaLinea GetInstancia()
        {
            if (_Instancia == null)
                _Instancia = new PersistenciaLinea();
            return _Instancia;
        }

        internal void AgregarLinea(int NroV, Linea unaLinea,SqlTransaction unaTran)
        {
            SqlCommand _Comando = new SqlCommand("AltaLinea", unaTran.Connection);
            _Comando.CommandType = CommandType.StoredProcedure;
            _Comando.Parameters.AddWithValue("@nroV", NroV);
            _Comando.Parameters.AddWithValue("@codA", unaLinea.UnArticulo.Codigo);
            _Comando.Parameters.AddWithValue("@cant", unaLinea.Cantidad);

            SqlParameter _Retorno = new SqlParameter("@Retorno", SqlDbType.Int);
            _Retorno.Direction = ParameterDirection.ReturnValue;
            _Comando.Parameters.Add(_Retorno);

            try
            {
                _Comando.Transaction = unaTran;
                _Comando.ExecuteNonQuery();

                int _Afectados = Convert.ToInt32(_Retorno.Value);
                if (_Afectados == -1)
                    throw new Exception("Error: la Venta no existe");
                else if (_Afectados == -2)
                    throw new Exception("Error: el Artículo no existe");
                else if (_Afectados == -3)
                    throw new Exception("Error: la Linea ya existe");
                else if (_Afectados == -4)
                    throw new Exception("Error no especificado al dar de alta la Linea");
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        internal List<Linea> ListarLineas(int NroV, Empleado EmpleadoLogeado)
        {         
            SqlConnection _Conexion = new SqlConnection(Conexion.Cnn(EmpleadoLogeado));
            SqlCommand _Comando = new SqlCommand("ListarLineas", _Conexion);
            _Comando.CommandType = CommandType.StoredProcedure;
            _Comando.Parameters.AddWithValue("@nroV", NroV);

            List<Linea> _Lista = new List<Linea>();
            Linea L = null;
            try
            {
                _Conexion.Open();
                SqlDataReader _Lector = _Comando.ExecuteReader();

                if (_Lector.HasRows)
                {
                    while (_Lector.Read())
                    {
                        L = new Linea((int)_Lector["nroVenta"], PersistenciaArticulo.GetInstancia().BuscarTodos((string)_Lector["codArt"], EmpleadoLogeado));
                        _Lista.Add(L);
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
            return _Lista;
        }
    }
}
