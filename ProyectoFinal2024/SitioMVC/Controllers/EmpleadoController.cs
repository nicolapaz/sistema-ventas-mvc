using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using EntidadesCompartidas;
using Logica;

namespace SitioMVC.Controllers
{
    public class EmpleadoController : Controller
    {
        // Logueo
        [HttpGet]
        public ActionResult FormLogueo()
        {
            return View();
        }

        [HttpPost]
        public ActionResult FormLogueo(string txtUsuario, string txtPass)
        {
            try
            {
                Empleado _unE = FabricaLogica.GetLogicaEmpleado().Logueo(txtUsuario, txtPass);
                if (_unE != null)
                {
                    Session["Logueo"] = _unE;
                    return RedirectToAction("FormListadoInteractivoArticulo", "Articulo");
                }
                else
                    return View();
            }
            catch (Exception ex)
            {
                ViewBag.Mensaje = ex.Message;
                return View();
            }
        }

        // Deslogueo
        public ActionResult Deslogueo()
        {
            return RedirectToAction("Index", "Home");
        }
    }
}