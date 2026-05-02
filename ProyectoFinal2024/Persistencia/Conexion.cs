using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EntidadesCompartidas;

namespace Persistencia
{
    internal class Conexion
    {
        internal static string Cnn(Empleado unEmp = null)
        {
            if (unEmp == null)
                return "Data Source =NICO; Initial Catalog = ProyectoFinal2024; Integrated Security = true";
            else
                return "Data Source =NICO; Initial Catalog = ProyectoFinal2024; User=" + unEmp.Usuario + "; Password=" + unEmp.Pass + "; TrustServerCertificate=True";
        }
    }
}
