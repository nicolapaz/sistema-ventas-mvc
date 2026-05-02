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
    public class Articulo
    {
        // Atributos
        private string _codigo;
        private string _nombre;
        private int _precio;
        private string _tipoPresentacion;
        private int _tamaño;
        private DateTime _fechaVenc;
        private Categoria _unaCategoria;

        // Propiedades
        [Required(ErrorMessage = "Ingrese el código del Artículo")]
        public string Codigo
        {
            get { return _codigo; }
            set { _codigo = value; }
        }
        [Required(ErrorMessage = "Debe ingresar el nombre del Artículo")]
        public string Nombre
        {
            get { return _nombre; }
            set { _nombre = value; }
        }
        [Required(ErrorMessage = "Debe ingresar el precio del Artículo")]
        public int Precio
        {
            get { return _precio; }
            set { _precio = value; }
        }
        [DisplayName("Tipo de presentación"), Required(ErrorMessage = "Debe ingresar el tipo de presentación del Artículo")]
        public string TipoPresentacion
        {
            get { return _tipoPresentacion; }
            set { _tipoPresentacion = value; }
        }
        [Required(ErrorMessage = "Debe ingresar el tamaño del Artículo")]
        public int Tamaño
        {
            get { return _tamaño; }
            set { _tamaño = value; }
        }
        [DataType(DataType.Date), DisplayName("Fecha de vencimiento"), Required(ErrorMessage = "Debe ingresar la Fecha de Vencimiento")]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:yyyy-MM-dd}")]
        public DateTime FechaVenc
        {
            get { return _fechaVenc; }
            set { _fechaVenc = value; }
        }
        public Categoria UnaCategoria
        {
            get { return _unaCategoria; }
            set { _unaCategoria = value; }
        }

        // Constructor por defecto
        public Articulo() { }

        // Constructor completo
        public Articulo(string pCodigo, string pNombre, int pPrecio, string pTipoPresentacion, int pTamaño, DateTime pFechaVenc, Categoria pUnaCategoria)
        {
            Codigo = pCodigo;
            Nombre = pNombre;
            Precio = pPrecio;
            TipoPresentacion = pTipoPresentacion;
            Tamaño = pTamaño;
            FechaVenc = pFechaVenc;
            UnaCategoria = pUnaCategoria;
        }

        // Validar 
        public void Validar()
        {
            if (string.IsNullOrWhiteSpace(this.Nombre))
                throw new Exception("Error: debe ingresar el nombre del Artículo");
            if (this.Codigo.Trim().Length != 10 && Regex.IsMatch(this.Codigo.Trim().ToUpper(), "%[^A-Z0-9]%"))
                throw new Exception("Error: el Codigo debe contener 10 caracteres, solo letras y numeros");
            if (this.Nombre.Trim().Length < 2 || this.Nombre.Trim().Length > 50)
                throw new Exception("Error: el nombre debe tener al menos 2 caracteres y un máximo de 50");
            if (this.Precio <= 0)
                throw new Exception("Error: el precio debe ser positivo");
            if (!(this.TipoPresentacion.Trim() == "Unidad") && !(this.TipoPresentacion.Trim() == "Blíster") && !(this.TipoPresentacion.Trim() == "Sobre") && !(this.TipoPresentacion.Trim() == "Frasco"))
                throw new Exception("Error: el tipo de presentación no es válido. Debe ser Unidad, Blíster, Sobre o Frasco");
            if (this.Tamaño <= 0)
                throw new Exception("Error: el tamaño debe ser positivo");
            if (this.UnaCategoria == null)
                throw new Exception("Error: debe indicarse la categoria del Articulo");
        }
    }
}
