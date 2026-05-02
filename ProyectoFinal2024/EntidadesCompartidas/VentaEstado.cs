using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace EntidadesCompartidas
{
    public class VentaEstado
    {
        // Atributos
        private Estado _unEstado;
        private DateTime _fecha;

        // Propiedades
        public Estado UnEstado
        {
            get { return _unEstado; }
            set { _unEstado = value; }
        }
        [DataType(DataType.Date)]
        public DateTime Fecha
        {
            get { return _fecha; }
            set { _fecha = value; }
        }

        // Constructor por defecto
        public VentaEstado() { }

        // Constructor completo
        public VentaEstado(Estado pUnEstado, DateTime pfecha)
        {
            UnEstado = pUnEstado;
            Fecha = pfecha;
        }

        // Validar 
        public void Validar()
        {
            if (this.UnEstado == null)
                throw new Exception("Error: debe seleccionar un Estado obligatoriamente");
        }
    }
}
