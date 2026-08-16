using Exercicio09_CadastroAlunos.Models;
using Exercicio09_CadastroAlunos.Services;

List<Aluno> alunos = new();

for (int i = 1; i <= 5; i++)
{
    Console.WriteLine($"\n--- Aluno {i} ---");
    alunos.Add(Apresentacao.CadastrarAluno());
}

Console.WriteLine("\n===== ALUNOS CADASTRADOS =====");
Apresentacao.MostrarAlunos(alunos);

Console.WriteLine("\n===== RESULTADO =====");
Apresentacao.MostrarResultado(alunos);