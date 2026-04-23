using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using Academico.Models;

namespace Academico.Controllers;

public class LoginController : Controller
{
    private readonly SignInManager<IdentityUser> _signInManager;

    public LoginController(SignInManager<IdentityUser> signInManager)
    {
        _signInManager = signInManager;
    }

    // 1. GET: Abre a tela de login
    [HttpGet]
    public IActionResult Index()
    {
        return View();
    }

    // 2. POST: Processa o login
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Index(Academico.Models.Login model)
    {
        try 
        {
            if (ModelState.IsValid)
            {
                var result = await _signInManager.PasswordSignInAsync(model.Email, model.Password, model.RememberMe, false);

                if (result.Succeeded)
                {
                    TempData["MensagemSucesso"] = "Bem-vindo ao Sistema Acadêmico!";
                    return RedirectToAction("Gerenciamento", "Painel");
                }

                TempData["MensagemErro"] = "E-mail ou senha incorretos.";
            }
        }
        catch (Exception ex)
        {
            TempData["MensagemErro"] = "Erro ao autenticar: " + ex.Message;
        }

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await _signInManager.SignOutAsync();
        TempData["MensagemSucesso"] = "Você saiu do sistema.";
        return RedirectToAction("Index", "Login");
    }


}