using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Q2
{
    public class Funcionário
    {
        //classe dos fucionário
        private string _nome;

        public string Nome { get => _nome; set => _nome = value; }

        public virtual void Trabalhar()
        {
            Console.WriteLine($"{Nome} está trabalhando sem reclamar");

        }
    }
}
