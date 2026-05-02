using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EntidadesCompartidas;

namespace Persistencia
{
    public interface IPersistenciaCategoria
    {
        void Alta(Categoria unaCategoria, Empleado EmpleadoLogeado);
        void Modificar(Categoria unaCategoria, Empleado EmpleadoLogeado);
        void Baja(Categoria unaCategoria, Empleado EmpleadoLogeado);
        Categoria Buscar(string pCodigo, Empleado EmpleadoLogeado);
        List<Categoria> Listar(Empleado EmpleadoLogeado);
    }
}
