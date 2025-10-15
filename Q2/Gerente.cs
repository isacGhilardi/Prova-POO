using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Q2
{
    public class Gerente : Funcionário
    {
        //classe dos gerente
        //polimorfismo em trabalhar
        public override void Trabalhar()
        {
            Console.WriteLine($"{Nome} está reclamando do trabalho dos outros");

        }
    }
}
