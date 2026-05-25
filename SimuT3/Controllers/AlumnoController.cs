using Newtonsoft.Json;
using SimuT3.Models;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;

namespace SimuT3.Controllers
{
    public class AlumnoController : Controller
    {
        private static List<Alumno> alumnos = new List<Alumno>();
        // GET: Alumno
        public ActionResult Index()
        {
            return View(alumnos);
        }
        public ActionResult Agregar()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Agregar(Alumno alumno)
        {
            if (alumnos.Any(a => a.Dni == alumno.Dni))
            {
                ViewBag.Mensaje = "El DNI ya existe";
                return View();
            }

            alumnos.Add(alumno);
            return RedirectToAction("Index");
        }

        public ActionResult Eliminar(string dni)
        {
            var alumno = alumnos.FirstOrDefault(a => a.Dni == dni);
            if(alumno != null)
            {
                alumnos.Remove(alumno);
            }
            return RedirectToAction("Index");
        }

        public ActionResult Serializar()
        {
            string ruta = Server.MapPath("~/App_Data/alumnos.json");
            string json = JsonConvert.SerializeObject(alumnos);


            System.IO.File.WriteAllText(ruta, json);

            TempData["Mensaje"] = "Datos almacenados correctamente";
            return RedirectToAction("index");
        }
    }
}