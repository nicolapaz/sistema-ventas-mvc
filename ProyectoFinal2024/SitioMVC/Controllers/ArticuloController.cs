using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using EntidadesCompartidas;
using Logica;

namespace SitioMVC.Controllers
{
    public class ArticuloController : Controller
    {
        // Listar Artículos
        public ActionResult FormArticulosListar(string Filtro)
        {
            try
            {
                if (!(Session["Logueo"] is Empleado))
                {
                    return RedirectToAction("Index", "Home");
                }

                List<Articulo> _ListaArt = FabricaLogica.GetLogicaArticulo().Listar((Empleado)Session["Logueo"]);

                if (_ListaArt.Count > 0)
                {
                    if (String.IsNullOrEmpty(Filtro))
                        return View(_ListaArt);
                    else
                    {
                        _ListaArt = (from unA in _ListaArt
                                     where unA.Nombre.ToLower().Contains(Filtro.ToLower())
                                     select unA).ToList();
                        return View(_ListaArt);
                    }
                }
                else
                    throw new Exception("No hay Articulos para mostrar");
            }
            catch (Exception ex)
            {
                ViewBag.Mensaje = ex.Message;
                return View(new List<Articulo>());
            }
        }

        // Modificar Artículo
        [HttpGet]
        public ActionResult FormArticuloModificar(string Codigo)
        {
            try
            {
                if (!(Session["Logueo"] is Empleado))
                {
                    return RedirectToAction("Index", "Home");
                }

                // Reuso memoria
                List<Categoria> _ListaCat = null;
                if (Session["ListaCat"] == null)
                {
                    _ListaCat = FabricaLogica.GetLogicaCategoria().Listar((Empleado)Session["Logueo"]).OrderBy(C => C.Nombre).ToList();
                    Session["ListaCat"] = _ListaCat;
                }
                else
                    _ListaCat = (List<Categoria>)Session["ListaCat"];

                ViewBag.ListaCategorias = new SelectList(_ListaCat, "Codigo", "Nombre");

                List<Articulo> _ListaArt = null;
                if (Session["ListaArt"] == null)
                {
                    _ListaArt = FabricaLogica.GetLogicaArticulo().Listar((Empleado)Session["Logueo"]);
                    Session["ListaArt"] = _ListaArt;
                }
                else
                    _ListaArt = (List<Articulo>)Session["ListaArt"];

                List<string> _ListaTP = (from unA in _ListaArt select unA.TipoPresentacion).Distinct().ToList();
                ViewBag.ListaTP = _ListaTP;

                Articulo _A = FabricaLogica.GetLogicaArticulo().Buscar(Codigo, (Empleado)Session["Logueo"]);

                if (_A != null)
                    return View(_A);
                else
                    throw new Exception("No existe el Articulo");
            }
            catch (Exception ex)
            {
                ViewBag.ListaCategorias = new SelectList(null);
                ViewBag.Mensaje = ex.Message;
                return View(new Articulo());
            }
        }

        [HttpPost]
        public ActionResult FormArticuloModificar(Articulo A)
        {
            try
            {
                // Ingreso Categoría manualmente
                A.UnaCategoria = FabricaLogica.GetLogicaCategoria().Buscar(A.UnaCategoria.Codigo, (Empleado)Session["Logueo"]);

                A.Validar();
                FabricaLogica.GetLogicaArticulo().Modificar(A, (Empleado)Session["Logueo"]);

                return RedirectToAction("FormArticulosListar", "Articulo");
            }
            catch (Exception ex)
            {
                List<Categoria> _ListaCat = (List<Categoria>)Session["ListaCat"];
                ViewBag.ListaCategorias = new SelectList(_ListaCat, "Codigo", "Nombre");
                ViewBag.Mensaje = ex.Message;
                return View(new Articulo());
            }
        }

        // Baja Artículo
        [HttpGet]
        public ActionResult FormArticuloEliminar(string Codigo)
        {
            try
            {
                if (!(Session["Logueo"] is Empleado))
                {
                    return RedirectToAction("Index", "Home");
                }

                Articulo _A = FabricaLogica.GetLogicaArticulo().Buscar(Codigo, (Empleado)Session["Logueo"]);
                if (_A != null)
                    return View(_A);
                else
                    throw new Exception("No existe el Articulo");
            }
            catch (Exception ex)
            {
                ViewBag.Mensaje = ex.Message;
                return View(new Articulo());
            }
        }

        [HttpPost]
        public ActionResult FormArticuloEliminar(Articulo A)
        {
            try
            {
                FabricaLogica.GetLogicaArticulo().Baja(A, (Empleado)Session["Logueo"]);

                return RedirectToAction("FormArticulosListar", "Articulo");
            }
            catch (Exception ex)
            {
                ViewBag.Mensaje = ex.Message;
                return View(A);
            }
        }

        // Alta Artículo
        [HttpGet]
        public ActionResult FormArticuloAlta()
        {
            try
            {
                if (!(Session["Logueo"] is Empleado))
                {
                    return RedirectToAction("Index", "Home");
                }

                // Reuso memoria
                List<Categoria> _ListaCat = null;
                if (Session["ListaCat"] == null)
                {
                    _ListaCat = FabricaLogica.GetLogicaCategoria().Listar((Empleado)Session["Logueo"]).OrderBy(C => C.Nombre).ToList();
                    Session["ListaCat"] = _ListaCat;
                }
                else
                    _ListaCat = (List<Categoria>)Session["ListaCat"];

                ViewBag.ListaCategorias = new SelectList(_ListaCat, "Codigo", "Nombre");

                List<Articulo> _ListaArt = null;
                if (Session["ListaArt"] == null)
                {
                    _ListaArt = FabricaLogica.GetLogicaArticulo().Listar((Empleado)Session["Logueo"]);
                    Session["ListaArt"] = _ListaArt;
                }
                else
                    _ListaArt = (List<Articulo>)Session["ListaArt"];

                List<string> _ListaTP = (from unA in _ListaArt select unA.TipoPresentacion).Distinct().ToList();
                ViewBag.ListaTP = _ListaTP;

                return View();
            }
            catch (Exception ex)
            {
                ViewBag.ListaCategorias = new SelectList(null);
                ViewBag.Mensaje = ex.Message;
                return View();
            }
        }

        [HttpPost]
        public ActionResult FormArticuloAlta(Articulo A)
        {
            try
            {
                if (A.UnaCategoria.Codigo != "Seleccionar Categoría")
                {
                    A.UnaCategoria = FabricaLogica.GetLogicaCategoria().Buscar(A.UnaCategoria.Codigo, (Empleado)Session["Logueo"]);
                    A.Validar();

                    FabricaLogica.GetLogicaArticulo().Alta(A, (Empleado)Session["Logueo"]);

                    return RedirectToAction("FormArticulosListar", "Articulo");
                }
                else
                {
                    ViewBag.Mensaje = "Debe seleccionar una Categoría válida";
                    List<Categoria> _ListaCat = (List<Categoria>)Session["ListaCat"];
                    ViewBag.ListaCategorias = new SelectList(_ListaCat, "Codigo", "Nombre");
                    return View();
                }
            }
            catch (Exception ex)
            {
                List<Categoria> _ListaCat = (List<Categoria>)Session["ListaCat"];
                ViewBag.ListaCategorias = new SelectList(_ListaCat, "Codigo", "Nombre");
                ViewBag.Mensaje = ex.Message;
                return View();
            }
        }

        // Consulta Artículo
        [HttpGet]
        public ActionResult FormArticuloConsultar(string Codigo)
        {
            try
            {
                if (!(Session["Logueo"] is Empleado))
                {
                    return RedirectToAction("Index", "Home");
                }

                Articulo _A = FabricaLogica.GetLogicaArticulo().Buscar(Codigo, (Empleado)Session["Logueo"]);
                if (_A != null)
                    return View(_A);
                else
                    throw new Exception("No existe el Articulo");
            }
            catch (Exception ex)
            {
                ViewBag.Mensaje = ex.Message;
                return View(new Articulo());
            }
        }

        // LISTADO INTERACTIVO ARTICULO
        public ActionResult FormListadoInteractivoArticulo(string Nombre, string Categoria)
        {
            try
            {
                if (!(Session["Logueo"] is Empleado))
                {
                    return RedirectToAction("Index", "Home");
                }

                List<Articulo> _ListaArt = FabricaLogica.GetLogicaArticulo().Listar((Empleado)Session["Logueo"]).OrderBy(A => A.Nombre).ToList();

                List<Categoria> _ListaCat = FabricaLogica.GetLogicaCategoria().Listar((Empleado)Session["Logueo"]).OrderBy(C => C.Nombre).ToList();
                ViewBag.ListaCategorias = new SelectList(_ListaCat, "Codigo", "Nombre");

                if (_ListaArt.Count > 0)
                {
                    if (!String.IsNullOrEmpty(Nombre))
                    {
                        _ListaArt = (from unA in _ListaArt
                                     where unA.Nombre.ToLower().Contains(Nombre.ToLower())
                                     select unA).ToList();
                    }

                    if (!String.IsNullOrEmpty(Categoria) && Categoria != "Seleccionar Categoría")
                    {
                        _ListaArt = (from unA in _ListaArt
                                     where unA.UnaCategoria.Codigo == Categoria
                                     select unA).ToList();
                    }
                    return View(_ListaArt);
                }
                else
                    throw new Exception("No hay Articulos para mostrar");
            }
            catch (Exception ex)
            {
                ViewBag.ListaCategorias = new SelectList(new List<Categoria>(), "Codigo", "Nombre");
                ViewBag.Mensaje = ex.Message;
                return View(new List<Articulo>());
            }
        }

        [HttpGet]
        public ActionResult FormVentasDelArticulo(string Codigo)
        {
            try
            {
                if (!(Session["Logueo"] is Empleado))
                {
                    return RedirectToAction("Index", "Home");
                }

                List<Venta> _ListaV = FabricaLogica.GetLogicaVenta().ListarVentas((Empleado)Session["Logueo"]).OrderBy(V => V.Fecha).ToList();

                if (_ListaV.Count > 0)
                {
                    _ListaV = (from unaV in _ListaV
                               from unaL in unaV.ListaL
                               where unaL.UnArticulo.Codigo == Codigo
                               select unaV).ToList();

                    if (_ListaV.Count == 0)
                        throw new Exception("Aún no hay Ventas asociadas al Artículo seleccionado");

                    return View(_ListaV);
                }
                else
                    throw new Exception("No hay Ventas para mostrar");
            }
            catch (Exception ex)
            {
                ViewBag.ListaCategorias = new SelectList(new List<Categoria>(), "Codigo", "Nombre");
                ViewBag.Mensaje = ex.Message;
                return View(new List<Venta>());
            }
        }

        [HttpGet]
        public ActionResult FormDatosArticulo(string Codigo)
        {
            try
            {
                if (!(Session["Logueo"] is Empleado))
                {
                    return RedirectToAction("Index", "Home");
                }

                Articulo _A = FabricaLogica.GetLogicaArticulo().Buscar(Codigo, (Empleado)Session["Logueo"]);
                if (_A != null)
                    return View(_A);
                else
                    throw new Exception("No existe el Articulo");
            }
            catch (Exception ex)
            {
                ViewBag.Mensaje = ex.Message;
                return View(new Articulo());
            }
        }
    }
}