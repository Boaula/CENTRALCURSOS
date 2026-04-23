using System.ComponentModel.DataAnnotations;

namespace Academico.Models;

public class Pessoa 
{
    [Key] // Define explicitamente como Chave Primária para o MySQL
    public int Id { get; set; }

    public string nome { get; set; } = string.Empty;

    public string cpf { get; set; } = string.Empty;

    public DateOnly dataNascimento { get; set; }
}