using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EntidadesCompartidas;
using Persistencia;

namespace Logica
{
    internal class LogicaArticulo:ILogicaArticulo
    {
        // Singleton
        private static LogicaArticulo _Instancia = null;
        private LogicaArticulo() { }
        public static LogicaArticulo GetInstancia()
        {
            if (_Instancia == null)
                _Instancia = new LogicaArticulo();
            return _Instancia;
        }

        public void Alta(Articulo unArticulo, Empleado EmpleadoLogeado)
        {
            FabricaPersistencia.GetPersistenciaArticulo().Alta(unArticulo, EmpleadoLogeado);
        }
        public void Modificar(Articulo unArticulo, Empleado EmpleadoLogeado)
        {
            FabricaPersistencia.GetPersistenciaArticulo().Modificar(unArticulo, EmpleadoLogeado);
        }
        public void Baja(Articulo unArticulo, Empleado EmpleadoLogeado)
        {
            FabricaPersistencia.GetPersistenciaArticulo().Baja(unArticulo, EmpleadoLogeado);
        }
        public Articulo Buscar(string pCodigo, Empleado EmpleadoLogeado)
        {
            return FabricaPersistencia.GetPersistenciaArticulo().Buscar(pCodigo, EmpleadoLogeado);
        }
        public List<Articulo> Listar(Empleado EmpleadoLogeado)
        {
            return FabricaPersistencia.GetPersistenciaArticulo().Listar(EmpleadoLogeado);
        }
    }
}
