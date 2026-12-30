using System;

namespace exec01
{
    internal class Program
    {
        static void Main(string[] args)
        {
           //1 – Crie uma classe chamada "Retângulo" que tenha os atributos "largura" e "altura". Adicione 
           //métodos para calcular a área e o perímetro do retângulo.
        }

        class Retangulo
        {
            private double largura;
            private double altura;

            public double Largura { get => largura; set => largura = value; }
            public double Altura { get => altura; set => altura = value; }

            public double CalcularArea()
            {
                return 0;
            }

            public double CalcularPerimetro()
            {
                return 0;
            }
        }
    }
}