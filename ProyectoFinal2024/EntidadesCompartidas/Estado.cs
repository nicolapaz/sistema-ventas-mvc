using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EntidadesCompartidas
{
    public class Estado
    {
        // Atributos
        private int _codigo;
        private string _nombre;

        // Propiedades
        public int Codigo
        {
            get { return _codigo; }
            set { _codigo = value; }
        }
        public string Nombre
        {
            get { return _nombre; }
            set { _nombre = value; }
        }
        
        // Constructor por defecto
        public Estado() { }

        // Constructor completo
        public Estado(int pCodigo, string pNombre)
        {
            Codigo = pCodigo;
            Nombre = pNombre;
        }
    }
}
