using System;

namespace exec07
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /*- Considere uma pilha P vazia e uma fila F não vazia. Utilizando apenas os métodos da fila e 
            da pilha, escreva uma função que inverta a ordem dos elementos da fila. */

            FilaCircular filaC = new FilaCircular(5);
            Pilha pilha = new Pilha(5);

            filaC.Adicionar(4);
            filaC.Adicionar(6);
            filaC.Adicionar(2);
            filaC.Adicionar(5);
            filaC.Adicionar(8);
            filaC.Adicionar(9);
            for (int i = 0; i < filaC.QuantidadeDeNumerosNaFila(); i++)
            {
                pilha.Inserir(filaC.Remover());
            }
            Console.WriteLine("4, 6, 2, 5, 8, 9");
            FilaCircular filaInvertida = new FilaCircular(5);
            for (int i = 0; i < filaInvertida.QuantidadeDeNumerosNaFila(); i++)
            {
                filaInvertida.Adicionar(pilha.Remover());
            }
            filaInvertida.Mostrar();
            
        }
    }

    class FilaCircular
    {
        int[] array;
        int primeiro, ultimo;

        public FilaCircular(int tamanho)
        {
            array = new int[tamanho + 1];
            primeiro = ultimo = 0;
        }


        public void Adicionar(int elemento)
        {
            if (((ultimo + 1) % array.Length) == primeiro)
            {
                throw new Exception("Erro!");
            }
            array[ultimo] = elemento;
            ultimo = (ultimo + 1) % array.Length;
        }

        public int Remover()
        {
            if (primeiro == ultimo)
            {
                throw new Exception("Erro!");
            }
            int elemento = array[primeiro];
            primeiro = (primeiro + 1) % array.Length;
            return elemento;
        }

        public int QuantidadeDeNumerosNaFila()
        {
            int count = 0;
            for (int i = primeiro; i < ultimo; i = (i + 1) % array.Length)
            {
                count += 1;
            }
            return count;
        }

        public int ExibirProximoDaFila()
        {
            if (primeiro == ultimo)
            {
                throw new Exception("Erro!");
            }
            return array[primeiro];
        }

        public void Mostrar()
        {
            if (primeiro == ultimo)
            {
                throw new Exception("Erro!");
            }
            for (int i = primeiro; i != ultimo; i = (i + 1) % array.Length)
            {
                Console.WriteLine(array[i]);
            }
        }
    }

    class Pilha
    {
        int[] array;
        int topo;

        public Pilha(int tamanho)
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
            if (topo == 0)
            {
                throw new Exception("Erro!");
            }
            int elemento = array[topo - 1];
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
    }
}