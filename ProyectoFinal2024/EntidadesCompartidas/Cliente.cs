using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace EntidadesCompartidas
{
    public class Cliente
    {
        // Atributos
        private int _ci;
        private string _nombre;
        private Int64 _numTC;
        private string _tel;

        // Propiedades
        public int CI
        {
            get { return _ci; }
            set { _ci = value; }
        }
        public string Nombre
        {
            get { return _nombre; }
            set { _nombre = value; }
        }
        [DisplayName("Número de tarjeta")]
        public Int64 NumTC
        {
            get { return _numTC; }
            set { _numTC = value; }
        }
        [DisplayName("Teléfono")]
        public string Tel
        {
            get { return _tel; }
            set { _tel = value; }
        }

        // Constructor por defecto
        public Cliente() { }

        // Constructor completo
        public Cliente(int pCI, string pNombre, Int64 pNumTC, string pTel)
        {
            CI = pCI;
            Nombre = pNombre;
            NumTC = pNumTC;
            Tel = pTel;
        }

        // Validar
        public void Validar()
        {
            if ((this.CI < 9000000) || (this.CI > 99999999))
                throw new Exception("Error: el valor de la cédula ingresada no es válido");
            if (this.Nombre.Trim().Length < 2 || this.Nombre.Trim().Length > 50)
                throw new Exception("Error: el nombre debe tener al menos 2 caracteres y un máximo de 50");
            if ((this.NumTC < 1000000000000000) || (this.NumTC > 9999999999999999))
                throw new Exception("Error: el número de tarjeta ingresado no es válido");
            if (this.Tel.Trim().Length < 8 || this.Tel.Trim().Length > 9)
                throw new Exception("Error: el número de teléfono debe contener 8 o 9 números");
            try
            {
                Convert.ToInt64(this.Tel);
            }
            catch
            {
                throw new Exception("Error: el telefono solo puede contener numeros");
            }
        }
    }
}
