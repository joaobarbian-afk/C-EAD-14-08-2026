using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Exercicio09_CadastroAlunos.Models;

namespace Exercicio09_CadastroAlunos.Services
{
    public class Apresentacao
    {
        public static Aluno CadastrarAluno()
        {
            Console.Write("Nome: ");
            string nome = Console.ReadLine()!;

            Console.Write("Idade: ");
            int idade = Convert.ToInt32(Console.ReadLine());

            Console.Write("Nota 1: ");
            double nota1 = Convert.ToDouble(Console.ReadLine());

            Console.Write("Nota 2: ");
            double nota2 = Convert.ToDouble(Console.ReadLine());

            return new Aluno
            {
                Nome = nome,
                Idade = idade,
                Nota1 = nota1,
                Nota2 = nota2
            };
        }

        public static double CalcularMedia(List<Aluno> alunos)
        {
            return alunos.Average(aluno => aluno.Media);
        }

        public static void MostrarAlunos(List<Aluno> alunos)
        {
            foreach (Aluno aluno in alunos)
            {
                Console.WriteLine(
                    $"{aluno.Nome} - Média: {aluno.Media:F2} - {aluno.Situacao}");
            }
        }

        public static void MostrarResultado(List<Aluno> alunos)
        {
            Aluno melhorAluno = alunos.MaxBy(aluno => aluno.Media)!;

            Console.WriteLine($"\nAluno com maior média: {melhorAluno.Nome}");
            Console.WriteLine($"Maior média: {melhorAluno.Media:F2}");
            Console.WriteLine($"Média geral da turma: {CalcularMedia(alunos):F2}");
        }
    }
}