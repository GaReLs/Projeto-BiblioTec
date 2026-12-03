using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using BiblioTec.Models;
using Microsoft.AspNetCore.Authorization;

namespace BiblioTec.Controllers;

public class HomeController : Controller
{
    [Authorize] // Verifica se o usuario é autorizado caso ele não for bloqueia a pagina
    public IActionResult Index()
    {
        return View();
    }

  

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
