using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EntidadesCompartidas;
using Persistencia;

namespace Logica
{
    internal class LogicaEstado:ILogicaEstado
    {
        // Singleton
        private static LogicaEstado _Instancia = null;
        private LogicaEstado() { }
        public static LogicaEstado GetInstancia()
        {
            if (_Instancia == null)
                _Instancia = new LogicaEstado();
            return _Instancia;
        }
        public Estado Buscar(int pCodigo, Empleado EmpleadoLogeado)
        {
            return FabricaPersistencia.GetPersistenciaEstado().Buscar(pCodigo, EmpleadoLogeado);
        }
        public List<Estado> Listar(Empleado EmpleadoLogeado)
        {
            return FabricaPersistencia.GetPersistenciaEstado().Listar(EmpleadoLogeado);
        }
    }
}
