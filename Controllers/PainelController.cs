using Microsoft.AspNetCore.Mvc;

namespace Academico.Controllers;

public class PainelController : Controller
{
    // Rota: /Painel/Gerenciamento
    public IActionResult Gerenciamento()
    {
        return View();
    }
}