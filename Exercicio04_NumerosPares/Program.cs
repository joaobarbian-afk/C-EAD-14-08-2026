int pares = 0;
int impares = 0;
int somaPares = 0;

for (int i = 1; i <= 10; i++)
{
    Console.Write($"Digite o {i}º número: ");
    int numero = Convert.ToInt32(Console.ReadLine());

    if (numero % 2 == 0)
    {
        pares++;
        somaPares += numero;
    }
    else
    {
        impares++;
    }
}

Console.WriteLine($"\nNúmeros pares: {pares}");
Console.WriteLine($"Números ímpares: {impares}");
Console.WriteLine($"Soma dos números pares: {somaPares}");