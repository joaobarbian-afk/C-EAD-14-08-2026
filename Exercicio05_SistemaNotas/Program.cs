Console.Write("Nome do aluno: ");
string nome = Console.ReadLine()!;

Console.Write("Nota 1: ");
double nota1 = Convert.ToDouble(Console.ReadLine());

Console.Write("Nota 2: ");
double nota2 = Convert.ToDouble(Console.ReadLine());

Console.Write("Nota 3: ");
double nota3 = Convert.ToDouble(Console.ReadLine());

double media = (nota1 + nota2 + nota3) / 3;

string situacao = media >= 7
    ? "Aprovado"
    : media >= 5
        ? "Recuperação"
        : "Reprovado";

Console.WriteLine($"\nAluno: {nome}");
Console.WriteLine($"Média: {media:F2}");
Console.WriteLine($"Situação: {situacao}");