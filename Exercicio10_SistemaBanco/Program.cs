using Exercicio10_SistemaBanco.Models;
using Exercicio10_SistemaBanco.Services;

Banco banco = new();

while (true)
{
    Apresentacao.MostrarMenu();

    Console.Write("Escolha uma opção: ");
    string opcao = Console.ReadLine()!;

    switch (opcao)
    {
        case "1":
            Apresentacao.ConsultarSaldo(banco);
            break;

        case "2":
            Apresentacao.Depositar(banco);
            break;

        case "3":
            Apresentacao.Sacar(banco);
            break;

        case "4":
            Console.WriteLine("Obrigado por utilizar o banco!");
            return;

        default:
            Console.WriteLine("Opção inválida!");
            break;
    }
}