using System;
using System.Collections.Generic;

namespace Q6
{
   
    public abstract class VeiculoLogistico
    {
        protected string identificacao;
        protected double capacidade;

        public string Identificacao
        {
            get { return identificacao; }
            set { identificacao = value; }
        }

        public double Capacidade
        {
            get { return capacidade; }
            set { capacidade = value; }
        }

        public abstract string RegistrarEntrega(string destino, double carga);
    }

    public class Caminhao : VeiculoLogistico
    {
        public override string RegistrarEntrega(string destino, double carga)
        {
            if (carga > capacidade)
                return $"Erro: carga ({carga}kg) excede a capacidade do caminhão ({capacidade}kg).";

            return $"Entrega registrada:\nVeículo: {identificacao}\nDestino: {destino}\nCarga: {carga}kg";
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            
       
            Caminhao caminhao = new Caminhao
            {
                Identificacao = "CAM1234",
                Capacidade = 5000
            };

            string resultado = caminhao.RegistrarEntrega("São Paulo", 3200);
            Console.WriteLine(resultado);
        }
    }
}
