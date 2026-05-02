using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EntidadesCompartidas;

namespace Persistencia
{
    public interface IPersistenciaCliente
    {
        void Alta(Cliente unCliente, Empleado EmpleadoLogeado);
        void Modificar(Cliente unCliente, Empleado EmpleadoLogeado);
        Cliente Buscar(int pCI, Empleado EmpleadoLogeado);
        List<Cliente> Listar(Empleado EmpleadoLogeado);
    }
}
