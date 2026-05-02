using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using EntidadesCompartidas;
using Logica;

namespace SitioMVC.Controllers
{
    public class CategoriaController : Controller
    {
        // Listar Categorias
        public ActionResult FormCategoriasListar(string Filtro)
        {
            try
            {
                if (!(Session["Logueo"] is Empleado))
                {
                    return RedirectToAction("Index", "Home");
                }

                List<Categoria> _ListaCat = FabricaLogica.GetLogicaCategoria().Listar((Empleado)Session["Logueo"]);

                if (_ListaCat.Count > 0)
                {
                    if (String.IsNullOrEmpty(Filtro))
                        return View(_ListaCat);
                    else
                    {
                        _ListaCat = (from unaC in _ListaCat
                                     where unaC.Nombre.ToLower().Contains(Filtro.ToLower())
                                     select unaC).ToList();
                        return View(_ListaCat);
                    }
                }
                else
                    throw new Exception("No hay Categorías para mostrar");
            }
            catch (Exception ex)
            {
                ViewBag.Mensaje = ex.Message;
                return View(new List<Categoria>());
            }
        }

        // Modificar Categoría
        [HttpGet]
        public ActionResult FormCategoriaModificar(string Codigo)
        {
            try
            {
                if (!(Session["Logueo"] is Empleado))
                {
                    return RedirectToAction("Index", "Home");
                }

                Categoria _C = FabricaLogica.GetLogicaCategoria().Buscar(Codigo, (Empleado)Session["Logueo"]);

                if (_C != null)
                    return View(_C);
                else
                    throw new Exception("No existe la Categoría");
            }
            catch (Exception ex)
            {
                ViewBag.Mensaje = ex.Message;
                return View(new Categoria());
            }
        }

        [HttpPost]
        public ActionResult FormCategoriaModificar(Categoria C)
        {
            try
            {
                C.Validar();

                FabricaLogica.GetLogicaCategoria().Modificar(C, (Empleado)Session["Logueo"]);

                return RedirectToAction("FormCategoriasListar", "Categoria");
            }
            catch (Exception ex)
            {
                ViewBag.Mensaje = ex.Message;
                return View(new Categoria());
            }
        }

        // Baja Categoría
        [HttpGet]
        public ActionResult FormCategoriaEliminar(string Codigo)
        {
            try
            {
                if (!(Session["Logueo"] is Empleado))
                {
                    return RedirectToAction("Index", "Home");
                }

                Categoria _C = FabricaLogica.GetLogicaCategoria().Buscar(Codigo, (Empleado)Session["Logueo"]);
                if (_C != null)
                    return View(_C);
                else
                    throw new Exception("No existe la Categoría");
            }
            catch (Exception ex)
            {
                ViewBag.Mensaje = ex.Message;
                return View(new Categoria());
            }
        }

        [HttpPost]
        public ActionResult FormCategoriaEliminar(Categoria C)
        {
            try
            {
                FabricaLogica.GetLogicaCategoria().Baja(C, (Empleado)Session["Logueo"]);

                return RedirectToAction("FormCategoriasListar", "Categoria");
            }
            catch (Exception ex)
            {
                ViewBag.Mensaje = ex.Message;
                return View(new Categoria());
            }
        }

        // Alta Categoría
        [HttpGet]
        public ActionResult FormCategoriaAlta()
        {
            if (!(Session["Logueo"] is Empleado))
            {
                return RedirectToAction("Index", "Home");
            }

            return View();
        }

        [HttpPost]
        public ActionResult FormCategoriaAlta(Categoria C)
        {
            try
            {
                C.Validar();

                FabricaLogica.GetLogicaCategoria().Alta(C, (Empleado)Session["Logueo"]);

                return RedirectToAction("FormCategoriasListar", "Categoria");
            }
            catch (Exception ex)
            {
                ViewBag.Mensaje = ex.Message;
                return View();
            }
        }

        // Consulta Categoría
        [HttpGet]
        public ActionResult FormCategoriaConsultar(string Codigo)
        {
            try
            {
                if (!(Session["Logueo"] is Empleado))
                {
                    return RedirectToAction("Index", "Home");
                }

                Categoria _C = FabricaLogica.GetLogicaCategoria().Buscar(Codigo, (Empleado)Session["Logueo"]);
                if (_C != null)
                    return View(_C);
                else
                    throw new Exception("No existe la Categoría");
            }
            catch (Exception ex)
            {
                ViewBag.Mensaje = ex.Message;
                return View(new Categoria());
            }
        }
    }
}