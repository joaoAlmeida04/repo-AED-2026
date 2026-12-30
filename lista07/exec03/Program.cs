using System;

namespace exec03
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Digite a quantidade de elementos da sequencia Fibonacci que deseja imprimir: ");
            int n = int.Parse(Console.ReadLine());
            Pilha pilhaFibonacci = new Pilha(n);
            pilhaFibonacci.Inserir(0);
            pilhaFibonacci.Inserir(1);
            pilhaFibonacci.preencherFibonacci();
            pilhaFibonacci.Mostrar();
        }

        class Pilha
        {
            int[] array;
            int topo;

            public Pilha()
            {
                inicializador(0);
            }

            public Pilha(int tamanho)
            {
                inicializador(tamanho);
            }
            private void inicializador(int tamanho)
            {
                this.array = new int[tamanho];
                this.topo = 0;
            }

            public void Inserir(int elemento)
            {
                if (topo == array.Length)
                {
                    throw new Exception("Erro!");
                }
                array[topo] = elemento;
                topo++;
            }
            public int Remover()
            {
                if(topo == 0)
                {
                    throw new Exception("Erro!");
                }
                int elemento = array[topo - 1];
                topo--;
                return elemento;
            }

            public void preencherFibonacci()
            {
                for (int i = 2; i < array.Length; i++)
                {
                    array[i] = array[i -2] + array[i -1];
                    topo++;
                }
            }

            public void Mostrar()
            {
                for (int i = topo - 1; i >= 0; i--)
                {
                    Console.WriteLine($"{array[i]}");
                }
            }
        }
    }
}