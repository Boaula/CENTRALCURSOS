namespace Academico.Models;
using System.ComponentModel.DataAnnotations;

public class Aluno : Pessoa 
{
    [Required(ErrorMessage = "O CPF é obrigatório.")]
    [RegularExpression(@"^\d{3}\.\d{3}\.\d{3}-\d{2}$", ErrorMessage = "Formato de CPF inválido (000.000.000-00).")]
    
    public string cpf { get; set; }
    public string matricula { get; set; } = string.Empty;

    public string curso { get; set; } = string.Empty;
}