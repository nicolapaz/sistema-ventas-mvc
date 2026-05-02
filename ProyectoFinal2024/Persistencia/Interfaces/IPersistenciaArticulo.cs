using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EntidadesCompartidas;

namespace Persistencia
{
    public interface IPersistenciaArticulo
    {
        void Alta(Articulo unArticulo, Empleado EmpleadoLogeado);
        void Modificar(Articulo unArticulo, Empleado EmpleadoLogeado);
        void Baja(Articulo unArticulo, Empleado EmpleadoLogeado);
        Articulo Buscar(string pCodigo, Empleado EmpleadoLogeado);
        List<Articulo> Listar(Empleado EmpleadoLogeado);
    }
}
