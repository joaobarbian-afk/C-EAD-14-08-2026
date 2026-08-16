int[] numeros = new int[10];

for (int i = 0; i < numeros.Length; i++)
{
    Console.Write($"Digite o {i + 1}º número: ");
    numeros[i] = Convert.ToInt32(Console.ReadLine());
}

int maior = numeros.Max();
int menor = numeros.Min();
int soma = numeros.Sum();
int pares = numeros.Count(n => n % 2 == 0);
int negativos = numeros.Count(n => n < 0);
double media = soma / (double)numeros.Length;

Console.WriteLine($"\nMaior número: {maior}");
Console.WriteLine($"Menor número: {menor}");
Console.WriteLine($"Soma: {soma}");
Console.WriteLine($"Média: {media:F2}");
Console.WriteLine($"Quantidade de pares: {pares}");
Console.WriteLine($"Quantidade de negativos: {negativos}");