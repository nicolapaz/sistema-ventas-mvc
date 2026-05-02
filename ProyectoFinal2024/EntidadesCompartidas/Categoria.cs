using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.RegularExpressions;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace EntidadesCompartidas
{
    public class Categoria
    {
        // Atributos
        private string _codigo;
        private string _nombre;

        // Propiedades
        public string Codigo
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
        public Categoria() { }

        // Constructor completo
        public Categoria(string pCodigo, string pNombre)
        {
            Codigo = pCodigo;
            Nombre = pNombre;
        }

        public void Validar()
        {
            if (string.IsNullOrWhiteSpace(this.Codigo))
                throw new Exception("Error: debe ingresar el Código de la Categoría");
            if (this.Codigo.Trim().Length != 6 && Regex.IsMatch(this.Codigo.Trim().ToUpper(), "%[^A-Z0-9]%"))
                throw new Exception("Error: el Codigo debe contener 10 caracteres, solo letras y numeros");
            if (this.Nombre.Trim().Length < 2 || this.Nombre.Trim().Length > 40)
                throw new Exception("Error: el nombre debe tener al menos 2 caracteres y un máximo de 40");
        }
    }
}
