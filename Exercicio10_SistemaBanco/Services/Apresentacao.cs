using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Exercicio10_SistemaBanco.Models;

namespace Exercicio10_SistemaBanco.Services
{
    public class Apresentacao
    {
        public static void MostrarMenu()
        {
            Console.WriteLine("\n===== BANCO =====");
            Console.WriteLine("1 - Consultar saldo");
            Console.WriteLine("2 - Depositar");
            Console.WriteLine("3 - Sacar");
            Console.WriteLine("4 - Sair");
        }

        public static void ConsultarSaldo(Banco banco)
        {
            Console.WriteLine($"Saldo atual: R$ {banco.ConsultarSaldo():F2}");
        }

        public static void Depositar(Banco banco)
        {
            Console.Write("Digite o valor do depósito: ");
            decimal valor = Convert.ToDecimal(Console.ReadLine());

            if (banco.Depositar(valor))
                Console.WriteLine($"Depósito realizado: R$ {valor:F2}");
            else
                Console.WriteLine("Valor inválido!");
        }

        public static void Sacar(Banco banco)
        {
            Console.Write("Digite o valor do saque: ");
            decimal valor = Convert.ToDecimal(Console.ReadLine());

            if (valor <= 0)
            {
                Console.WriteLine("Valor inválido!");
                return;
            }

            if (valor > banco.ConsultarSaldo())
            {
                Console.WriteLine("Saldo insuficiente!");
                return;
            }

            banco.Sacar(valor);
            Console.WriteLine($"Saque realizado: R$ {valor:F2}");
        }
    }
}