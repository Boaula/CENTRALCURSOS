using Microsoft.EntityFrameworkCore;
using Academico.Models; // Ajuste para o nome do seu projeto se for diferente
using Microsoft.AspNetCore.Identity.EntityFrameworkCore; // ESSENCIAL
using Microsoft.AspNetCore.Identity; // ESSENCIAL

namespace Academico.Models;

public class BibliotecaContext : IdentityDbContext<IdentityUser>
{
    public BibliotecaContext(DbContextOptions<BibliotecaContext> options) : base(options)
    {
    }

    // Cada DbSet abaixo será mapeado para uma tabela individual [cite: 266, 270]
    public DbSet<Aluno> Alunos { get; set; }
    public DbSet<Professor> Professores { get; set; }

    // Cada DbSet vira uma tabela no MySQL
    //public DbSet<Aluno> Alunos { get; set; }
    //public DbSet<Professor> Professores { get; set; }
    //public DbSet<Pessoa> Pessoas { get; set; }
}