using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EntidadesCompartidas;

namespace Logica
{
    public interface ILogicaVenta
    {
        void Alta(Venta unaVenta, Empleado EmpleadoLogeado);
        List<Venta> ListarVentas(Empleado EmpleadoLogeado);
        void ActualizarEstado(Venta unaVenta, Empleado EmpleadoLogeado);
    }
}
