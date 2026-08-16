int maior = int.MinValue;
int menor = int.MaxValue;
int soma = 0;
int maiores = 0;
int menores = 0;

for (int i = 1; i <= 10; i++)
{
    Console.Write($"Digite a idade da {i}ª pessoa: ");
    int idade = Convert.ToInt32(Console.ReadLine());

    maior = Math.Max(maior, idade);
    menor = Math.Min(menor, idade);
    soma += idade;

    if (idade >= 18)
        maiores++;
    else
        menores++;
}

double media = soma / 10.0;

Console.WriteLine($"\nMaior idade: {maior}");
Console.WriteLine($"Menor idade: {menor}");
Console.WriteLine($"Média das idades: {media:F2}");
Console.WriteLine($"Maiores de idade: {maiores}");
Console.WriteLine($"Menores de idade: {menores}");