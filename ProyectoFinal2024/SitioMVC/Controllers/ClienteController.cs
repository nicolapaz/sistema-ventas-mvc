using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using EntidadesCompartidas;
using Logica;

namespace SitioMVC.Controllers
{
    public class ClienteController : Controller
    {
        // Listar Clientes
        public ActionResult FormClientesListar(string Filtro)
        {
            try
            {
                if (!(Session["Logueo"] is Empleado))
                {
                    return RedirectToAction("Index", "Home");
                }

                List<Cliente> _ListaCli = FabricaLogica.GetLogicaCliente().Listar((Empleado)Session["Logueo"]);

                if (_ListaCli.Count > 0)
                {
                    if (String.IsNullOrEmpty(Filtro))
                        return View(_ListaCli);
                    else
                    {
                        _ListaCli = (from unC in _ListaCli
                                     where unC.Nombre.ToLower().Contains(Filtro.ToLower())
                                     select unC).ToList();
                        return View(_ListaCli);
                    }
                }
                else
                    throw new Exception("No hay Clientes para mostrar");
            }
            catch (Exception ex)
            {
                ViewBag.Mensaje = ex.Message;
                return View(new List<Cliente>());
            }
        }

        // Modificar Cliente
        [HttpGet]
        public ActionResult FormClienteModificar(int CI)
        {
            try
            {
                if (!(Session["Logueo"] is Empleado))
                {
                    return RedirectToAction("Index", "Home");
                }

                Cliente _C = FabricaLogica.GetLogicaCliente().Buscar(CI, (Empleado)Session["Logueo"]);

                if (_C != null)
                    return View(_C);
                else
                    throw new Exception("No existe el Cliente");
            }
            catch (Exception ex)
            {
                ViewBag.Mensaje = ex.Message;
                return View(new Cliente());
            }
        }

        [HttpPost]
        public ActionResult FormClienteModificar(Cliente C)
        {
            try
            {
                C.Validar();

                FabricaLogica.GetLogicaCliente().Modificar(C, (Empleado)Session["Logueo"]);

                return RedirectToAction("FormClientesListar", "Cliente");
            }
            catch (Exception ex)
            {
                ViewBag.Mensaje = ex.Message;
                return View(new Cliente());
            }
        }

        // Alta Cliente
        [HttpGet]
        public ActionResult FormClienteAlta()
        {
            if (!(Session["Logueo"] is Empleado))
            {
                return RedirectToAction("Index", "Home");
            }

            return View();
        }

        [HttpPost]
        public ActionResult FormClienteAlta(Cliente C)
        {
            try
            {
                C.Validar();

                FabricaLogica.GetLogicaCliente().Alta(C, (Empleado)Session["Logueo"]);

                return RedirectToAction("FormClientesListar", "Cliente");
            }
            catch (Exception ex)
            {
                ViewBag.Mensaje = ex.Message;
                return View();
            }
        }

        // Consulta Cliente
        [HttpGet]
        public ActionResult FormClienteConsultar(int CI)
        {
            try
            {
                if (!(Session["Logueo"] is Empleado))
                {
                    return RedirectToAction("Index", "Home");
                }

                Cliente _C = FabricaLogica.GetLogicaCliente().Buscar(CI, (Empleado)Session["Logueo"]);
                if (_C != null)
                    return View(_C);
                else
                    throw new Exception("No existe el Cliente");
            }
            catch (Exception ex)
            {
                ViewBag.Mensaje = ex.Message;
                return View(new Cliente());
            }
        }

        // LISTADO INTERACTIVO CLIENTE
        public ActionResult FormListadoInteractivoCliente(string Nombre)
        {
            try
            {
                if (!(Session["Logueo"] is Empleado))
                {
                    return RedirectToAction("Index", "Home");
                }

                List<Cliente> _ListaCli = FabricaLogica.GetLogicaCliente().Listar((Empleado)Session["Logueo"]).OrderBy(C => C.Nombre).ToList();

                if (_ListaCli.Count > 0)
                {
                    if (!String.IsNullOrEmpty(Nombre))
                    {
                        _ListaCli = (from unC in _ListaCli
                                     where unC.Nombre.ToLower().Contains(Nombre.ToLower())
                                     select unC).ToList();
                    }

                    return View(_ListaCli);
                }
                else
                    throw new Exception("No hay Clientes para mostrar");
            }
            catch (Exception ex)
            {
                ViewBag.Mensaje = ex.Message;
                return View(new List<Cliente>());
            }
        }

        [HttpGet]
        public ActionResult FormVentasDelCliente(int CI)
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
                               where unaV.UnCliente.CI == CI
                               select unaV).ToList();

                    if (_ListaV.Count == 0)
                        throw new Exception("El Cliente aún no tiene Ventas asociadas");

                    return View(_ListaV);
                }
                else
                    throw new Exception("No hay Ventas para mostrar");
            }
            catch (Exception ex)
            {
                ViewBag.Mensaje = ex.Message;
                return View(new List<Venta>());
            }
        }

        [HttpGet]
        public ActionResult FormArticulosDelCliente(int CI)
        {
            try
            {
                if (!(Session["Logueo"] is Empleado))
                {
                    return RedirectToAction("Index", "Home");
                }

                List<Venta> _ListaV = FabricaLogica.GetLogicaVenta().ListarVentas((Empleado)Session["Logueo"]).OrderBy(V => V.Fecha).ToList();
                List<Articulo> _ListaA = null;
                if (_ListaV.Count > 0)
                {
                    _ListaA = (from unaV in _ListaV
                               where unaV.UnCliente.CI == CI
                               from unaL in unaV.ListaL
                               group unaL.UnArticulo by unaL.UnArticulo.Codigo into grupoA
                               orderby grupoA.First().Nombre
                               select grupoA.First()).ToList();

                    if (_ListaA.Count == 0)
                        throw new Exception("El Cliente aún no compró Artículos");

                    return View(_ListaA);
                }
                else
                    throw new Exception("No hay Ventas para mostrar");
            }
            catch (Exception ex)
            {
                ViewBag.Mensaje = ex.Message;
                return View(new List<Articulo>());
            }
        }
    }
}