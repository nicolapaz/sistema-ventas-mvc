using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EntidadesCompartidas;
using Persistencia;

namespace Logica
{
    internal class LogicaCliente:ILogicaCliente
    {
        // Singleton
        private static LogicaCliente _Instancia = null;
        private LogicaCliente() { }
        public static LogicaCliente GetInstancia()
        {
            if (_Instancia == null)
                _Instancia = new LogicaCliente();
            return _Instancia;
        }
        public void Alta(Cliente unCliente, Empleado EmpleadoLogeado)
        {
            FabricaPersistencia.GetPersistenciaCliente().Alta(unCliente, EmpleadoLogeado);
        }
        public void Modificar(Cliente unCliente, Empleado EmpleadoLogeado)
        {
            FabricaPersistencia.GetPersistenciaCliente().Modificar(unCliente, EmpleadoLogeado);
        }
        public Cliente Buscar(int pCI, Empleado EmpleadoLogeado)
        {
            return FabricaPersistencia.GetPersistenciaCliente().Buscar(pCI, EmpleadoLogeado);
        }
        public List<Cliente> Listar(Empleado EmpleadoLogeado)
        {
            return FabricaPersistencia.GetPersistenciaCliente().Listar(EmpleadoLogeado);
        }
    }
}