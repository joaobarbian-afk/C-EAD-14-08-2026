Console.Write("Digite a temperatura em Celsius: ");
double celsius = Convert.ToDouble(Console.ReadLine()!);

double fahrenheit = celsius * 1.8 + 32;
double kelvin = celsius + 273.15;

Console.WriteLine($"Temperatura em Fahrenheit: {fahrenheit:F2}");
Console.WriteLine($"Temperatura em Kelvin: {kelvin:F2}");