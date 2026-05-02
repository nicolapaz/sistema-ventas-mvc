using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EntidadesCompartidas;

namespace Logica
{
    public interface ILogicaEstado
    {
        Estado Buscar(int pCodigo, Empleado EmpleadoLogeado);
        List<Estado> Listar(Empleado EmpleadoLogeado);
    }
}
