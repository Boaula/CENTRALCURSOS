using Academico.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Academico.Controllers;

public class HomeController : Controller
{
    private readonly BibliotecaContext _context;

    // Construtor: Recebe o banco de dados
    public HomeController(BibliotecaContext context)
    {
        _context = context;
    }

    public IActionResult Index()
    {
        return View();
    }
}