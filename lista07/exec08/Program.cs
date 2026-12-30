using System;

namespace exec08
{
    internal class Program
    {
        static void Main(string[] args)
        {
            HistoricoLimitado hist = new HistoricoLimitado();
            bool rodar = true;
            do
            {
                Console.WriteLine("=======================================");
                Console.WriteLine("1) Adicionar URL");
                Console.WriteLine("2) Exibir Historico");
                Console.WriteLine("3) Encerrar");
                Console.WriteLine("=======================================");
                int opcao = int.Parse(Console.ReadLine());
                switch (opcao)
                {
                    case 1:
                        Console.WriteLine("Digite a URL a ser inserida: ");
                        string url = Console.ReadLine();
                        hist.AdicionarURL(url);
                        break;

                    case 2:
                        hist.ExibirHistorico();
                        break;

                    case 3:
                        Console.WriteLine("Adeus!");
                        rodar = false;
                        break;
                    default:
                        Console.WriteLine("Opção Invalida");
                        break;
                }
            } while (rodar);
        }

        class HistoricoLimitado
        {
            string[] array;
            int primeiro, ultimo;

            public HistoricoLimitado()
            {
                inicializar(4);
            }

            private void inicializar(int tamanho)
            {
                array = new string[tamanho + 1];
                primeiro = ultimo = 0;
            }

            public void AdicionarURL(string elemento)
            {
                if (((ultimo + 1) % array.Length) == primeiro)
                {
                    array[primeiro] = elemento;
                }
                else
                {
                    array[ultimo] = elemento;
                    ultimo = (ultimo + 1) % array.Length;
                }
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

            public void ExibirHistorico()
            {
                int i = primeiro;
                Console.WriteLine("[");
                while (i != ultimo)
                {
                    Console.WriteLine(array[i] + " ");
                    i = (i + 1) % array.Length;
                }
                Console.WriteLine("]");
            }
        }
    }
}