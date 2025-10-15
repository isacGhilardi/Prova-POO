using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Q1
{
    public class Program
    {
        public static void Main(string[] args)
        {
            Livro livro = new Livro();
            livro.Titulo = "Markão da quebrada";
            livro.Autor = "Markão";
            Console.WriteLine($"Titulo : {livro.Titulo}");
            Console.WriteLine($"Autor : {livro.Autor}");



        }
    }
}