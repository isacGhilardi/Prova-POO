using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Q2
{
    public class Program
    {
        public static void Main(string[] args) { 
        List<Funcionário> ListaFunc = new List<Funcionário>();

            ListaFunc.Add(new Funcionário { Nome = "Isac" });
            ListaFunc.Add(new Gerente { Nome = "Gleison" });

            foreach (var membro in ListaFunc)
            {
                membro.Trabalhar();
            }
        }
    }
}

