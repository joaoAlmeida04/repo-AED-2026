using System;

namespace exec06
{
    internal class Program
    {
        static void Main(string[] args)
        {
            FilaCircular fila = new FilaCircular();
            bool executar = true;

            do
            {
                Console.WriteLine("==============================================");
                Console.WriteLine("1) Adicionar um cliente à fila");
                Console.WriteLine("2) Atender um cliente ");
                Console.WriteLine("3) Exibir o número de clientes na fila ");
                Console.WriteLine("4) Exibir o próximo cliente a ser atendido ");
                Console.WriteLine("5) Encerrar");
                Console.WriteLine("==============================================");
                int opcao = int.Parse(Console.ReadLine());
                switch (opcao)
                {
                    case 1:
                        Console.WriteLine("Digite o nome do cliente a ser inserido na fila: ");
                        string nomeCliente = Console.ReadLine();
                        fila.Adicionar(nomeCliente);
                        Console.WriteLine("Cliente adicionado!");
                        break;

                    case 2:
                        string proximoDaFila = fila.Remover();
                        Console.WriteLine($"Chegou sua vez: {proximoDaFila}!");
                        break;

                    case 3:
                        Console.WriteLine($"O númer de clientes da fila é: {fila.NumeroClientesFila()}");
                        break;

                    case 4:
                        Console.WriteLine($"O próximo a ser atendido é: {fila.ExibirProximoDaFila()}");
                        break;

                    case 5:
                        Console.WriteLine("Adeus!");
                        executar = false;
                        break;

                    default:
                        Console.WriteLine("Opção invalida!");
                        break;
                }
            } while (executar);
        }

        class FilaCircular
        {
            string[] array;
            int primeiro, ultimo;

            public FilaCircular(int tamanho)
            {
                inicializar(tamanho);
            }
            public FilaCircular()
            {
                inicializar(5);
            }

            private void inicializar(int tamanho)
            {
                array = new string[tamanho + 1];
                primeiro = ultimo = 0;
            }

            public void Adicionar(string elemento)
            {
                if (((ultimo + 1) % array.Length) == primeiro)
                {
                    throw new Exception("Erro!");
                }
                array[ultimo] = elemento;
                ultimo = (ultimo + 1) % array.Length;
            }

            public string Remover()
            {
                if (primeiro == ultimo)
                {
                    throw new Exception("Erro!");
                }
                string elemento = array[primeiro];
                primeiro = (primeiro + 1) % array.Length;
                return elemento;
            }

            public int NumeroClientesFila()
            {
                int count = 0;
                for (int i = primeiro; i < ultimo; i = (i + 1) % array.Length)
                {
                    count += 1;
                }
                return count;
            }

            public string ExibirProximoDaFila()
            {
                if (primeiro == ultimo)
                {
                    throw new Exception("Erro!");
                }
                return array[primeiro];
            }
        }
    }
}