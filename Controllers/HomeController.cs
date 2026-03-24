using System.Diagnostics;
using CineStarWebPractica.Models;
using Microsoft.AspNetCore.Mvc;

namespace CineStarWebPractica.Controllers
{
    public class HomeController : Controller
    {
        dao.daoCine daoCine = new dao.daoCine();
        dao.daoPelicula daoPelicula = new dao.daoPelicula();
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult cine()
        {
            return View();
        }

        public IActionResult cines()
        {
            return View();
        }

        public IActionResult verPeliculas(int id)
        {
            return View(verPeliculas(id));
        }

        public IActionResult verPelicula(int id)
        {
            return View();
        }

    }
}
