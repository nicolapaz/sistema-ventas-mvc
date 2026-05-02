using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EntidadesCompartidas
{
    public class Linea
    {
        // Atributos
        private int _cantidad;
        private Articulo _unArticulo;

        // Propiedades
        public int Cantidad
        {
            get { return _cantidad; }
            set { _cantidad = value; }
        }
        public Articulo UnArticulo
        {
            get { return _unArticulo; }
            set { _unArticulo = value; }
        }

        // Constructor por defecto
        public Linea() { }

        // Constructor completo
        public Linea(int pCantidad, Articulo pUnArticulo)
        {
            Cantidad = pCantidad;
            UnArticulo = pUnArticulo;
        }

        // Validar 
        public void Validar()
        {
            if (this.Cantidad <= 0)
                throw new Exception("Error: la cantidad a vender debe ser positiva");
            if (this.UnArticulo == null)
                throw new Exception("Error: debe seleccionar una Articulo obligatoriamente");
        }
    }
}
