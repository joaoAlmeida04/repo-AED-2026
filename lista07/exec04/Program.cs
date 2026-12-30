using System;
using System.Globalization;

namespace exec04
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //receber string e inverter usando pilha
            Console.WriteLine("Digite a string que será invertida: ");
            string palavra = Console.ReadLine();
            Pilha pilha = new Pilha(palavra.Length);
            pilha.PreencherComChar(palavra);
            string palavraInvertida = pilha.inverterString();
            Console.WriteLine($"A palavra invertida fica assim: {palavraInvertida}");
        }

        class Pilha
        {
            char[] array;
            int topo;

            public Pilha(int tamanho)
            {
                Inicializador(tamanho);
            }
            private void Inicializador(int tamanho)
            {
                this.array = new char[tamanho];
                this.topo = 0;
            }
            public void Inserir(char elemento)
            {
                if (topo == array.Length)
                {
                    throw new Exception("Erro!");
                }
                array[topo] = elemento;
                topo++;
            }
            public char Remover()
            {
                if (topo == 0)
                {
                    throw new Exception("Erro!");
                }
                char elemento = array[topo - 1];
                topo--;
                return elemento;
            }

            public void Mostrar()
            {
                for (int i = topo - 1; i >= 0; i--)
                {
                    Console.WriteLine($"{array[i]}");
                }
            }

            public void PreencherComChar(string palavra)
            {
                for (int i = topo; i < palavra.Length; i++)
                {
                    array[topo] = palavra[i];
                    topo++;
                }
            }

            public string inverterString()
            {
                string palavraInvertida= "";
                while(topo > 0)
                {
                    palavraInvertida += Remover();
                }
                return palavraInvertida;
            }
        }
    }
}