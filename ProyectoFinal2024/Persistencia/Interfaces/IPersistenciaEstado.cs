using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EntidadesCompartidas;

namespace Persistencia
{
    public interface IPersistenciaEstado
    {
        Estado Buscar(int pCodigo, Empleado EmpleadoLogeado);
        List<Estado> Listar(Empleado EmpleadoLogeado);
    }
}
