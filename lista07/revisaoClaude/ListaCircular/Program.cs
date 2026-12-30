using System;
using System.Security.Cryptography;

namespace ListaCricular
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Fila f = new Fila(4);
            f.AdicionarUrl("www.google.com");
            f.AdicionarUrl("www.netflix.com");
            f.AdicionarUrl("www.amazonPrime.com");
            f.AdicionarUrl("www.Tester.com");

            f.ExibirHistorico();

            f.AdicionarUrl("www.inserindo1.com");
            f.ExibirHistorico();
            f.AdicionarUrl("www.punpkin.com");
            f.ExibirHistorico();
        }
        class Fila
        {
            private string[] array;
            private int primeiro, ultimo;
            public Fila()
            {
                inicializar(5);
            }
            public Fila(int tamanho)
            {
                inicializar(tamanho);
            }
            public void inicializar(int tamanho)
            {
                array = new string[tamanho + 1];
                primeiro = ultimo = 0;
            }
            public void AdicionarUrl(string url)
            {
                if ((ultimo + 1) % array.Length == primeiro)
                {
                    array[primeiro] = url;
                }
                else
                {
                    array[ultimo] = url;
                    ultimo = (ultimo + 1) % array.Length;
                }

            }

            public void ExibirHistorico()
            {
                if (primeiro == ultimo)
                {
                    throw new Exception("Erro!");
                }
                Console.WriteLine("===================================");
                for (int i = 0; i < ultimo; i = (i + 1) % array.Length)
                {
                    Console.WriteLine(array[i]);
                }
                Console.WriteLine("===================================");
            }
        }
    }
}