using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Exercicio09_CadastroAlunos.Models
{
    public class Aluno
    {
    public string Nome { get; set; } = string.Empty;
    public int Idade { get; set; }
    public double Nota1 { get; set; }
    public double Nota2 { get; set; }

    public double Media => (Nota1 + Nota2) / 2;

    public string Situacao =>
        Media >= 7 ? "Aprovado" :
        Media >= 5 ? "Recuperação" :
        "Reprovado";
    }
}