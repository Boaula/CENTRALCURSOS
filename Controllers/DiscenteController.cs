using Academico.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;

namespace Academico.Controllers;

public class DiscenteController : Controller
{
    private readonly BibliotecaContext _context;

    public DiscenteController(BibliotecaContext context)
    {
        _context = context;
    }

    // GET: /Discente (Antiga rota Home/Discente)
    public async Task<IActionResult> Index()
    {
        var alunos = await _context.Alunos.ToListAsync();
        return View(alunos);
    }

    // GET: /Discente/Create
    // RESTRITO AO ADM: Somente o Admin acessa a tela de cadastro
    [Authorize(Roles = "Admin")]
    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    // RESTRITO AO ADM: Somente o Admin acessa a tela de cadastro
    [Authorize(Roles = "Admin")]    
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Aluno aluno)
    {
        try 
        {
            if (ModelState.IsValid)
            {
                _context.Add(aluno);
                await _context.SaveChangesAsync();
                
                TempData["MensagemSucesso"] = $"O aluno {aluno.nome} foi cadastrado com sucesso!";
                
                // Redireciona para o Painel conforme sua regra de negócio
                return RedirectToAction("Gerenciamento", "Painel");
            }
            TempData["MensagemErro"] = "Não foi possível cadastrar. Verifique os dados.";
        }
        catch (Exception ex)
        {
            TempData["MensagemErro"] = "Erro técnico ao acessar o MySQL: " + ex.Message;
        }
        
        return View(aluno);
    }
}