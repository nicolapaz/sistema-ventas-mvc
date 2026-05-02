using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Persistencia
{
    public class FabricaPersistencia
    {
        public static IPersistenciaEmpleado GetPersistenciaEmpleado()
        {
            return (PersistenciaEmpleado.GetInstancia());
        }
        public static IPersistenciaCliente GetPersistenciaCliente()
        {
            return (PersistenciaCliente.GetInstancia());
        }
        public static IPersistenciaCategoria GetPersistenciaCategoria()
        {
            return (PersistenciaCategoria.GetInstancia());
        }
        public static IPersistenciaArticulo GetPersistenciaArticulo()
        {
            return (PersistenciaArticulo.GetInstancia());
        }
        public static IPersistenciaVenta GetPersistenciaVenta()
        {
            return (PersistenciaVenta.GetInstancia());
        }
        public static IPersistenciaEstado GetPersistenciaEstado()
        {
            return (PersistenciaEstado.GetInstancia());
        }
    }
}
