using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using ModeloEF;
using System.Data;
using System.Data.SqlClient;

public partial class _Default : System.Web.UI.Page
{
    // Variables
    ProyectoFinal2024Entities MiContexto = null;
    List<Articulo> _ListaArticulos = null;
    List<Articulo> _ListaFiltradaA = null;
    List<Categoria> _ListaCategorias = null;

    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (!IsPostBack)
            {
                if (Application["Contexto"] == null)
                    Application["Contexto"] = new ProyectoFinal2024Entities();

                MiContexto = (ProyectoFinal2024Entities)Application["Contexto"];
                Session["ListaArticulos"] = Session["ListaFiltradaA"] = _ListaArticulos = _ListaFiltradaA = MiContexto.Articulo.Where(A => A.fechaVenc > DateTime.Now && A.activoA == true).OrderBy(A => A.nombreArt).ToList();

                gvArticulos.DataSource = _ListaArticulos;
                gvArticulos.DataBind();

                Session["ListaCategorias"] = _ListaCategorias = MiContexto.Categoria.Where(C => C.activoC == true).OrderBy(C => C.nombreCat).ToList();
                ddlCategoria.DataSource = _ListaCategorias;
                ddlCategoria.DataTextField = "nombreCat";
                ddlCategoria.DataBind();
                ddlCategoria.Items.Insert(0, "Seleccione Categoría");
            }
            else
            {
                MiContexto = Application["Contexto"] as ProyectoFinal2024Entities;
                _ListaArticulos = Session["ListaArticulos"] as List<Articulo>;
                _ListaFiltradaA = Session["ListaFiltradaA"] as List<Articulo>;
                _ListaCategorias = Session["ListaCategorias"] as List<Categoria>;
            }
        }
        catch (Exception ex)
        {
            lblError.Text = ex.Message;
        }
    }
    protected void gvArticulos_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        try
        {
            if (_ListaFiltradaA != null)
            {
                gvArticulos.PageIndex = e.NewPageIndex;
                gvArticulos.DataSource = _ListaFiltradaA;
                gvArticulos.DataBind();
            }
            else
            {
                gvArticulos.PageIndex = e.NewPageIndex;
                gvArticulos.DataSource = _ListaArticulos;
                gvArticulos.DataBind();
            }
        }
        catch (Exception ex)
        {
            lblError.Text = ex.Message;
        }
    }

    protected void gvArticulos_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            Articulo _ArtSel = null;
            int _indiceSel = (gvArticulos.PageIndex * gvArticulos.PageSize) + gvArticulos.SelectedIndex;

            if (_ListaFiltradaA == null)
                _ArtSel = _ListaArticulos[_indiceSel];
            else
                _ArtSel = _ListaFiltradaA[_indiceSel];

            // Cargo datos
            lblCodigo.Text = _ArtSel.codigoArt;
            lblNombre.Text = _ArtSel.nombreArt;
            lblPrecio.Text = Convert.ToString(_ArtSel.precio);
            lblTipo.Text = _ArtSel.tipoPresentacion;
            if (_ArtSel.tipoPresentacion == "Unidad")
                lblTamaño.Text = Convert.ToString(_ArtSel.tamaño) + " unidad/es";

            else if (_ArtSel.tipoPresentacion == "Blíster")
                lblTamaño.Text = Convert.ToString(_ArtSel.tamaño) + " pastillas";

            else if (_ArtSel.tipoPresentacion == "Sobre")
                lblTamaño.Text = Convert.ToString(_ArtSel.tamaño) + " gramos";

            else if (_ArtSel.tipoPresentacion == "Frasco")
                lblTamaño.Text = Convert.ToString(_ArtSel.tamaño) + " ml";

            lblFecha.Text = _ArtSel.fechaVenc.ToString("yyyy-MM-dd");
            lblCategoría.Text = _ArtSel.Categoria.nombreCat;
            List<Linea> _lineas = MiContexto.Linea.ToList();
            int cantVentas = (from unA in _lineas
                              where unA.Articulo.codigoArt == _ArtSel.codigoArt
                              select unA).Count();
            lblCantVentas.Text = Convert.ToString(cantVentas);
        }
        catch (Exception ex)
        {
            lblError.Text = ex.Message;
        }
    }
    private void LimpiarDatos()
    {
        lblCodigo.Text = "";
        lblNombre.Text = "";
        lblPrecio.Text = "";
        lblTipo.Text = "";
        lblTamaño.Text = "";
        lblFecha.Text = "";
        lblCategoría.Text = "";
        lblCantVentas.Text = "";
    }
    protected void btnLimpiar_Click(object sender, EventArgs e)
    {
        try
        {
            gvArticulos.DataSource = _ListaArticulos;
            gvArticulos.PageIndex = 0;
            gvArticulos.SelectedIndex = -1;
            gvArticulos.DataBind();

            Session["ListaFiltradaA"] = _ListaFiltradaA = _ListaArticulos;

            txtBuscadorNom.Text = "";
            ddlCategoria.SelectedIndex = 0;

            lblError.Text = "";
            LimpiarDatos();
        }
        catch (Exception ex)
        {
            lblError.Text = ex.Message;
        }
    }

    protected void btnFiltrar_Click(object sender, EventArgs e)
    {
        try
        {
            lblError.Text = "";
            LimpiarDatos();
            List<Articulo> _listaA = _ListaArticulos;

            // Doy msj de error si no ingresó nada
            if (txtBuscadorNom.Text.Trim().Length == 0 && ddlCategoria.SelectedIndex == 0)
                throw new Exception("Alerta: aún no se han ingresado datos para filtrar");

            // Filtro de categoria
            if (ddlCategoria.SelectedIndex > 0)
            {
                Categoria unaC = _ListaCategorias[ddlCategoria.SelectedIndex - 1];
                _listaA = (from unA in _listaA
                           where unA.Categoria.codigoCat == unaC.codigoCat
                           select unA).ToList();
            }

            // Filtro por nombre
            if (txtBuscadorNom.Text.Trim().Length > 0)
            {
                string _nomArt = txtBuscadorNom.Text.Trim().ToLower();
                _listaA = (from unA in _listaA
                           where unA.nombreArt.ToLower().Contains(_nomArt)
                           select unA).ToList();
            }
            // Resultado
            Session["ListaFiltradaA"] = _ListaFiltradaA = _listaA;

            if (_ListaFiltradaA.Count == 0)
            {
                lblError.Text = "No hay resultados para el filtro propuesto";
                gvArticulos.DataSource = null;
                gvArticulos.DataBind();
            }
            else
            {
                gvArticulos.DataSource = _ListaFiltradaA;
                gvArticulos.DataBind();
            }
        }
        catch (Exception ex)
        {
            lblError.Text = ex.Message;
        }
    }
}