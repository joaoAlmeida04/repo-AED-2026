using System;

namespace exec04
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Stack<int> pilha = new Stack<int>();

            Console.WriteLine("Digite um valor para imprimir os n elementos da sequencia de Fibonacci, sendo n > 3!");
            int n = int.Parse(Console.ReadLine());


            pilha.Push(0);
            pilha.Push(1);
            int num=0;

            for (int i = 2; i < n; i++)
            {
                num = (num-1) + (num-2);
                pilha.Push(num);
                num++;
            }

            foreach (int v in pilha)
            {
                Console.WriteLine(v);
            }
        }
    }
}