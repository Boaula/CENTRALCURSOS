using Academico.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;

namespace Academico.Controllers;

public class DocenteController : Controller
{
    private readonly BibliotecaContext _context;

    public DocenteController(BibliotecaContext context)
    {
        _context = context;
    }

    // GET: /Docente
    public async Task<IActionResult> Index(string buscaNome, string buscaEmail, string buscaArea)
    {
        // Mantém os termos de busca na tela para o usuário ver o que filtrou
        ViewData["FiltroNome"] = buscaNome;
        ViewData["FiltroEmail"] = buscaEmail;
        ViewData["FiltroArea"] = buscaArea;

        // Criamos a consulta inicial baseada em Professores
        var query = _context.Professores.AsQueryable();

        // Filtro por Nome (verifica se a propriedade na Model é 'nome')
        if (!string.IsNullOrEmpty(buscaNome))
        {
            query = query.Where(p => p.nome.Contains(buscaNome));
        }

        // Filtro por E-mail
        if (!string.IsNullOrEmpty(buscaEmail))
        {
            query = query.Where(p => p.email.Contains(buscaEmail));
        }

        // Filtro por Área (verifica se a propriedade na Model é 'area')
        if (!string.IsNullOrEmpty(buscaArea))
        {
            query = query.Where(p => p.area == buscaArea);
        }

        // Executa a busca no MySQL e retorna para a View
        var docentes = await query.ToListAsync();
        return View(docentes);
    }

    // Caso queira adicionar criação de docentes no futuro:
    [Authorize(Roles = "Admin")]    
    public IActionResult Create()
    {
        return View();
    }

    //Tratamento de erro ao cadastrar
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Professor professor)
    {
        try 
        {
            if (ModelState.IsValid)
            {
                _context.Add(professor);
                await _context.SaveChangesAsync();
                
                TempData["MensagemSucesso"] = $"Professor(a) {professor.nome} foi cadastrado com sucesso!";
                
                // Redireciona para o Painel conforme sua regra de negócio
                return RedirectToAction("Gerenciamento", "Painel");
            }
            TempData["MensagemErro"] = "Não foi possível cadastrar. Verifique os dados.";
        }
        catch (Exception ex)
        {
            TempData["MensagemErro"] = "Erro técnico ao acessar o MySQL: " + ex.Message;
        }
        
        return View(professor);
    }
}