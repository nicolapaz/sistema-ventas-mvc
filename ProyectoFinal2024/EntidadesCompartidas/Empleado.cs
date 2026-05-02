using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace EntidadesCompartidas
{
    public class Empleado
    {
        // Atributos
        private string _usuario;
        private string _nombre;
        private string _pass;

        // Propiedades
        [Required(ErrorMessage = "Ingrese el usuario")]
        public string Usuario
        {
            get { return _usuario; }
            set { _usuario = value; }
        }
        public string Nombre
        {
            get { return _nombre; }
            set { _nombre = value; }
        }
        [Required(ErrorMessage = "Ingrese la contraseña")]
        public string Pass
        {
            get { return _pass; }
            set { _pass = value; }
        }

        // Constructor por defecto
        public Empleado() { }

        // Constructor completo
        public Empleado(string pUsuario, string pNombre, string pPass)
        {
            Usuario = pUsuario;
            Nombre = pNombre;
            Pass = pPass;
        }

        // Validar 
        public void Validar()
        {
            if (this.Usuario.Trim().Length < 2 || this.Usuario.Trim().Length > 20)
                throw new Exception("Error: el Usuario debe tener al menos 2 caracteres y un máximo de 20");
            if (this.Nombre.Trim().Length < 2 || this.Nombre.Trim().Length > 50)
                throw new Exception("Error: el nombre debe tener al menos 2 caracteres y un máximo de 50");
            if (this.Pass.Trim().Length < 2 || this.Pass.Trim().Length > 10)
                throw new Exception("Error: la contraseña debe tener al menos 2 caracteres y un máximo de 10");
        }
    }
}
