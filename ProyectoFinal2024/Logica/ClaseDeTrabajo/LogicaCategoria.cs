using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EntidadesCompartidas;
using Persistencia;

namespace Logica
{
    internal class LogicaCategoria:ILogicaCategoria
    {
        // Singleton
        private static LogicaCategoria _Instancia = null;
        private LogicaCategoria() { }
        public static LogicaCategoria GetInstancia()
        {
            if (_Instancia == null)
                _Instancia = new LogicaCategoria();
            return _Instancia;
        }
        public void Alta(Categoria unaCategoria, Empleado EmpleadoLogeado)
        {
            FabricaPersistencia.GetPersistenciaCategoria().Alta(unaCategoria, EmpleadoLogeado);
        }
        public void Modificar(Categoria unaCategoria, Empleado EmpleadoLogeado)
        {
            FabricaPersistencia.GetPersistenciaCategoria().Modificar(unaCategoria, EmpleadoLogeado);
        }
        public void Baja(Categoria unaCategoria, Empleado EmpleadoLogeado)
        {
            FabricaPersistencia.GetPersistenciaCategoria().Baja(unaCategoria, EmpleadoLogeado);
        }
        public Categoria Buscar(string pCodigo, Empleado EmpleadoLogeado)
        {
            return FabricaPersistencia.GetPersistenciaCategoria().Buscar(pCodigo, EmpleadoLogeado);
        }
        public List<Categoria> Listar(Empleado EmpleadoLogeado)
        {
            return FabricaPersistencia.GetPersistenciaCategoria().Listar(EmpleadoLogeado);
        }
    }
}
