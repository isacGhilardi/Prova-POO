using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Q3
{
    public class ContaBancaria
    {
        private decimal _saldo;

        // Propriedade com validação
        public decimal Saldo
        {
            get { return _saldo; }
            private set
            {
                if (value >= 0)
                    _saldo = value;
                else
                    Console.WriteLine("Erro: o saldo não pode ser negativo!");
            }
        }

        // Método para depositar
        public void Depositar(decimal valor)
        {
            if (valor > 0)
                Saldo += valor;
            else
                Console.WriteLine("Depósito inválido. Valor deve ser positivo.");
        }

        // Método para sacar
        public void Sacar(decimal valor)
        {
            if (valor <= 0)
            {
                Console.WriteLine("Saque inválido. Valor deve ser positivo.");
            }
            else if (valor > Saldo)
            {
                Console.WriteLine("Saldo insuficiente para o saque.");
            }
            else
            {
                Saldo -= valor;
            }
        }
    }
    public class Program
        {
            public static void Main(string[] args) { 
                ContaBancaria minhaConta = new ContaBancaria();
                minhaConta.Depositar(10);
                minhaConta.Sacar(10);
                Console.WriteLine($"Saldo : {minhaConta.Saldo}");
            }
        }
    }

