using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using EntidadesCompartidas;
using Logica;

namespace SitioMVC.Controllers
{
    public class VentaController : Controller
    {
        // Listado de Articulos
        public ActionResult FormElegirArticulos(string Filtro)
        {
            try
            {
                if (!(Session["Logueo"] is Empleado))
                {
                    return RedirectToAction("Index", "Home");
                }

                if (Session["ErrorV"] != null)
                {
                    ViewBag.Mensaje = Session["ErrorV"].ToString();
                    Session["ErrorV"] = "";
                }

                List<Linea> _listaL;
                if (Session["Lineas"] == null)
                {
                    Session["Lineas"] = new List<Linea>();
                }
                else
                    _listaL = (List<Linea>)Session["Lineas"];
               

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

        // Agregar linea
        public ActionResult AgregarLinea(string Codigo, int Cant)
        {
            try
            {
                // Obtengo la lista de Lineas cargadas
                List<Linea> listaL = (List<Linea>)Session["Lineas"];

                // Busco el Artículo en la base de datos
                Articulo _A = FabricaLogica.GetLogicaArticulo().Buscar(Codigo, (Empleado)Session["Logueo"]);

                if (_A != null)
                {
                    // Verifico si ya está en la lista para sumar cantidad
                    Linea unaL = listaL.FirstOrDefault(L => L.UnArticulo.Codigo == _A.Codigo);

                    if (unaL != null)
                    {
                        unaL.Cantidad += Cant;
                    }
                    else
                    {
                        Linea nuevaL = new Linea(Cant, _A);
                        nuevaL.Validar();
                        listaL.Add(nuevaL);
                        Session["ListaLineas"] = listaL;
                    }
                }
                else
                {
                    Session["ErrorV"] = "Articulo no existe o cantidad ingresada no es positiva - No se agregó";
                }

                return RedirectToAction("FormElegirArticulos");
            }
            catch (Exception ex)
            {
                Session["ErrorV"] = ex.Message;
                return RedirectToAction("FormElegirArticulos", "Venta");
            }
        }

        // Ver Artículos agregados
        public ActionResult FormVerArticulosAgregados()
        {
            try
            {
                if (!(Session["Logueo"] is Empleado))
                {
                    return RedirectToAction("Index", "Home");
                }

                List<Linea> lista = (List<Linea>)Session["Lineas"];

                if (lista.Count > 0)
                    return View(lista);
                else
                    throw new Exception("No se han agregado Articulos en la Venta");
            }
            catch (Exception ex)
            {
                ViewBag.Mensaje = ex.Message;
                return View(new List<Linea>());
            }
        }

        // Limpiar lista Artículos agregados
        public ActionResult LimpiarLineas()
        {
            try
            {
                Session["Lineas"] = null;
                return RedirectToAction("FormElegirArticulos");
            }
            catch (Exception ex)
            {
                ViewBag.Mensaje = ex.Message;
                return RedirectToAction("FormElegirArticulos");
            }
        }


        // Finalizar Venta
        [HttpGet]
        public ActionResult FormFinalizarVenta()
        {
            try
            {
                if (!(Session["Logueo"] is Empleado))
                {
                    return RedirectToAction("Index", "Home");
                }

                // Cargar lista clientes
                List<Cliente> _ListaC = FabricaLogica.GetLogicaCliente().Listar((Empleado)Session["Logueo"]).OrderBy(C => C.Nombre).ToList();
                _ListaC.Insert(0, new Cliente(0, "Seleccionar Cliente", 0, ""));
                ViewBag.Clientes = new SelectList(_ListaC, "CI", "Nombre");
                Session["ListaCli"] = _ListaC;

                return View();
            }
            catch (Exception ex)
            {
                ViewBag.Clientes = new SelectList(null);
                ViewBag.Mensaje = ex.Message;
                return View();
            }
        }

        [HttpPost]
        public ActionResult FormFinalizarVenta(Venta V)
        {
            try
            {
                V.UnCliente = FabricaLogica.GetLogicaCliente().Buscar(V.UnCliente.CI ,(Empleado)Session["Logueo"]);

                V.ListaE = new List<VentaEstado>();
                V.ListaL = (List<Linea>)Session["Lineas"];

                int _precio = 0;
                foreach (Linea L in V.ListaL)
                {
                    int total = L.UnArticulo.Precio * L.Cantidad;
                    _precio += total;
                }
                V.Precio = _precio;
                
                V.Validar();
                FabricaLogica.GetLogicaVenta().Alta(V, (Empleado)Session["Logueo"]);

                return RedirectToAction("FormAltaExito", "Venta");
            }
            catch (Exception ex)
            {
                List<Cliente> _ListaC = (List<Cliente>)Session["ListaCli"];
                ViewBag.Clientes = new SelectList(_ListaC, "CI", "Nombre");
                Session["ErrorV"] = ex.Message;
                return RedirectToAction("FormAltaError", "Venta");
            }
        }

        // Manejo errores Venta 
        public ActionResult FormAltaExito()
        {
            if (!(Session["Logueo"] is Empleado))
            {
                return RedirectToAction("Index", "Home");
            }

            Session["ErrorV"] = "";
            Session["Lineas"] = null;
            return View();
        }
        public ActionResult FormAltaError()
        {
            if (!(Session["Logueo"] is Empleado))
            {
                return RedirectToAction("Index", "Home");
            }

            ViewBag.Mensaje = Session["ErrorV"].ToString();
            return View();
        }


        // Seguimiento de Venta
        public ActionResult FormListaSeguimientoVentas(string Estado, string Fecha)
        {
            try
            {
                if (!(Session["Logueo"] is Empleado))
                {
                    return RedirectToAction("Index", "Home");
                }

                List<Venta> _ListaV = FabricaLogica.GetLogicaVenta().ListarVentas((Empleado)Session["Logueo"]);
                Session["ListaVentas"] = _ListaV;

                List<Estado> _listaE = FabricaLogica.GetLogicaEstado().Listar((Empleado)Session["Logueo"]);
                _listaE.Insert(0, new Estado(0, "Seleccionar Estado"));
                ViewBag.ListaEstados = new SelectList(_listaE, "Codigo", "Nombre");

                // Reviso filtros
                if (_ListaV.Count > 0)
                {
                    if (!String.IsNullOrEmpty(Estado) && Estado != "0")
                    {
                        _ListaV = (from unaV in _ListaV
                                   where unaV.ListaE.Last().UnEstado.Codigo == Convert.ToInt32(Estado)
                                   select unaV).ToList();
                    }
                    if (!String.IsNullOrEmpty(Fecha))
                    {
                        DateTime _Fecha = Convert.ToDateTime(Fecha);
                        _ListaV = (from unaV in _ListaV
                                   where unaV.Fecha.Date == _Fecha.Date
                                   select unaV).ToList();
                    }

                    return View(_ListaV);
                }
                else
                    throw new Exception("No hay Ventas para mostrar");
            }
            catch (Exception ex)
            {
                ViewBag.ListaEstados = new SelectList(new List<string>());
                ViewBag.Mensaje = ex.Message;
                return View(new List<Venta>());
            }
        }

        // Actualizar estado de la Venta
        public ActionResult ActualizarEstado(int Numero)
        {
            try
            {
                Venta unaV = ((List<Venta>)Session["ListaVentas"]).Where(V => V.Numero == Numero).FirstOrDefault();

                if (unaV != null)
                    FabricaLogica.GetLogicaVenta().ActualizarEstado(unaV, (Empleado)Session["Logueo"]);              

                return RedirectToAction("FormListaSeguimientoVentas");
            }
            catch (Exception ex)
            {
                ViewBag.Mensaje = ex.Message;
                return RedirectToAction("FormListaSeguimientoVentas", "Venta");
            }
        }
    }
}