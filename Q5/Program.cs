using System;
using System.Collections.Generic;

namespace Q5
{
    public interface IAnimal
    {
        void EmitirSom();
    }

    public class Cachorro : IAnimal
    {
        public void EmitirSom()
        {
            Console.WriteLine("Cachorro: Au Au!");
        }
    }

    public class Gato : IAnimal
    {
        public void EmitirSom()
        {
            Console.WriteLine("Gato: Miau!");
        }
    
    public static void Main(string[] args) {
            Console.WriteLine("=== INTERFACE IANIMAL ===");
            List<IAnimal> animais = new List<IAnimal>
            {
                new Cachorro(),
                new Gato()
            };

            foreach (IAnimal animal in animais)
            {
                animal.EmitirSom();
            }
            Console.WriteLine();

        }
    } 
}
