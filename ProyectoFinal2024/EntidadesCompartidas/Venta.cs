using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace EntidadesCompartidas
{
    public class Venta
    {
        // Atributos
        private int _numero;
        private DateTime _fecha;
        private string _direccion;
        private int _precio;
        private Cliente _unCliente;
        private List<Linea> _listaL;
        private List<VentaEstado> _listaE;

        // Propiedades
        public int Numero
        {
            get { return _numero; }
            set { _numero = value; }
        }
        [DataType(DataType.Date)]
        public DateTime Fecha
        {
            get { return _fecha; }
            set { _fecha = value; }
        }
        [Required(ErrorMessage = "Debe ingresar la dirección de entrega de la Venta")]
        public string Direccion
        {
            get { return _direccion; }
            set { _direccion = value; }
        }
        public int Precio
        {
            get { return _precio; }
            set { _precio = value; }
        }
        public Cliente UnCliente
        {
            get { return _unCliente; }
            set { _unCliente = value; }
        }
        public List<Linea> ListaL
        {
            get { return _listaL; }
            set { _listaL = value; }
        }
        public List<VentaEstado> ListaE
        {
            get { return _listaE; }
            set { _listaE = value; }
        }
        // Constructor por defecto
        public Venta() { }

        // Constructor completo
        public Venta(int pNumero, DateTime pFecha, string pDireccion, int pPrecio, Cliente pUnCliente, List<Linea> pListaL, List<VentaEstado> pListaE)
        {
            Numero = pNumero;
            Fecha = pFecha;
            Direccion = pDireccion;
            Precio = pPrecio;
            UnCliente = pUnCliente;
            ListaL = pListaL;
            ListaE = pListaE;
        }

        // Validar 
        public void Validar()
        {
            if (string.IsNullOrWhiteSpace(this.Direccion))
                throw new Exception("Error: debe ingresarse una Dirección");
            if (this.Direccion.Trim().Length < 2 || this.Direccion.Trim().Length > 250)
                throw new Exception("Error: la dirección de envío debe tener al menos 2 caracteres y un máximo de 250");
            if (this.Precio <= 0)
                throw new Exception("Error: el precio debe ser positivo");
            if (this.UnCliente == null)
                throw new Exception("Error: debe seleccionar el Cliente que realiza la compra");
            if (this.ListaL == null)
                throw new Exception("Error: la venta debe contar con lineas");
            if (this.ListaL.Count == 0)
                throw new Exception("Error: la lineas deben contar con al menos 1 Articulo");
            if (this.ListaE == null)
                throw new Exception("Error: la venta debe contar con estados");
        }
    }
}
