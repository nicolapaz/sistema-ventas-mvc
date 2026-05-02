using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EntidadesCompartidas;
using Persistencia;

namespace Logica
{
    internal class LogicaVenta:ILogicaVenta
    {
        // Singleton
        private static LogicaVenta _Instancia = null;
        private LogicaVenta() { }
        public static LogicaVenta GetInstancia()
        {
            if (_Instancia == null)
                _Instancia = new LogicaVenta();
            return _Instancia;
        }
        public void Alta(Venta unaVenta, Empleado EmpleadoLogeado)
        {
            FabricaPersistencia.GetPersistenciaVenta().Alta(unaVenta, EmpleadoLogeado);
        }
        public List<Venta> ListarVentas(Empleado EmpleadoLogeado)
        {
            return FabricaPersistencia.GetPersistenciaVenta().ListarVentas(EmpleadoLogeado);
        }
        public void ActualizarEstado(Venta unaVenta, Empleado EmpleadoLogeado)
        {
            FabricaPersistencia.GetPersistenciaVenta().ActualizarEstado(unaVenta, EmpleadoLogeado);
        }
    }
}
