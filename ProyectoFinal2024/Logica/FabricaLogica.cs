using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Logica
{
    public class FabricaLogica
    {
        public static ILogicaEmpleado GetLogicaEmpleado()
        {
            return (LogicaEmpleado.GetInstancia());
        }
        public static ILogicaCliente GetLogicaCliente()
        {
            return (LogicaCliente.GetInstancia());
        }
        public static ILogicaCategoria GetLogicaCategoria()
        {
            return (LogicaCategoria.GetInstancia());
        }
        public static ILogicaArticulo GetLogicaArticulo()
        {
            return (LogicaArticulo.GetInstancia());
        }
        public static ILogicaVenta GetLogicaVenta()
        {
            return (LogicaVenta.GetInstancia());
        }
        public static ILogicaEstado GetLogicaEstado()
        {
            return (LogicaEstado.GetInstancia());
        }
    }
}
