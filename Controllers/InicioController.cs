using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using EstanteDigitalPrevia.Models;

namespace EstanteDigitalPrevia.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;
        public HomeController(ILogger<HomeController> logger, IConfiguration config)
    {
        _logger = logger;
    }

    public IActionResult Index()
    {
        return View();
    }

    public IActionResult Detalle(int id)
    {
        Console.WriteLine(id);
        Disco disco = DiscoRepositorio.ObtenerPorId(id);

        ViewBag.Disco = disco;

        return View();
    }



    public IActionResult AgregarDisco()
    {
        return View();
    }

    [HttpPost]
    public IActionResult GuardarDiscoNuevo(Disco disco){
        Console.WriteLine("GUARADR..." + disco.Titulo);

        bool ExisteDisco = DiscoRepositorio.ExisteTituloDisco(disco.Titulo);
                Console.WriteLine(ExisteDisco);
        if (ExisteDisco)
        {
            ViewBag.Error = "Ya existe un disco con ese título";
            ViewBag.existe = true;

            return View("AgregarDisco"); 
        }
        else
        {
            DiscoRepositorio.GuardarDisco(disco);
            return RedirectToAction("EstanteDigital"); 
        }

        
        

        
    }

    public IActionResult EstanteDigital()
    {
        List<Disco> discos = DiscoRepositorio.ObtenerTodos();
        ViewBag.Discos = discos;

        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }

    public IActionResult ObtenerTemas (int id)
    {
       var disco = DiscoRepositorio.ObtenerTemas(id);
    if (disco == null)
    {
         ViewBag.Error2 = "no se encontro";
    }

    return View("Detalle"); 
    }


}
