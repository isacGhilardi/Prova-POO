using System;
using System.Collections.Generic;

namespace Q4
{
    public abstract class Veiculo
    {
        public abstract double CalcularVelocidadeMaxima();
    }

    public class Moto : Veiculo
    {
        public override double CalcularVelocidadeMaxima()
        {
            // Valor  apenas para exemplo
            return 180.5;
        }
    }

    public class pogram
    {
        public static void Main(string[] args)
        {
           
            Moto moto = new Moto();
            Console.WriteLine($"Velocidade máxima da moto: {moto.CalcularVelocidadeMaxima()} km/h\n");

        }
    }
}