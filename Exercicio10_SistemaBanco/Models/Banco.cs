using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Exercicio10_SistemaBanco.Models
{
    public class Banco
    {
        private decimal _saldo = 1000m;

        public decimal ConsultarSaldo()
        {
            return _saldo;
        }

        public bool Depositar(decimal valor)
        {
            if (valor <= 0)
                return false;

            _saldo += valor;
            return true;
        }

        public bool Sacar(decimal valor)
        {
            if (valor <= 0 || valor > _saldo)
                return false;

            _saldo -= valor;
            return true;
        }
    }
}