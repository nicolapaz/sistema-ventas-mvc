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
    internal class PersistenciaVentaEstado
    {
        // Singleton
        private static PersistenciaVentaEstado _Instancia = null;
        private PersistenciaVentaEstado() { }
        public static PersistenciaVentaEstado GetInstancia()
        {
            if (_Instancia == null)
                _Instancia = new PersistenciaVentaEstado();
            return _Instancia;
        }

        internal List<VentaEstado> ListarEstados(int NroV, Empleado EmpleadoLogeado)
        {
            SqlConnection _Conexion = new SqlConnection(Conexion.Cnn(EmpleadoLogeado));
            SqlCommand _Comando = new SqlCommand("ListarEstados", _Conexion);
            _Comando.CommandType = CommandType.StoredProcedure;
            _Comando.Parameters.AddWithValue("@nroV", NroV);

            List<VentaEstado> _ListaVE = new List<VentaEstado>();
            VentaEstado VE = null;
            try
            {
                _Conexion.Open();
                SqlDataReader _Lector = _Comando.ExecuteReader();

                if (_Lector.HasRows)
                {
                    while (_Lector.Read())
                    {
                        VE = new VentaEstado(PersistenciaEstado.GetInstancia().Buscar((int)_Lector["codigoE"], EmpleadoLogeado), (DateTime)_Lector["fechaE"]);
                        _ListaVE.Add(VE);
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
            return _ListaVE;
        }
    }
}
