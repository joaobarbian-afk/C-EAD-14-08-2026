Console.Write("Digite um número: ");
int n = int.Parse(Console.ReadLine()!);

int soma = 0;

for (int i = 1; i <= n; i++)
    soma += i;

Console.WriteLine($"Soma: {soma}");