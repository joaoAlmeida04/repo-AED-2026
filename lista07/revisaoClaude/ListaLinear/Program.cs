using System;

namespace ListaLinear
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Digite o tamanho da lista: ");
            int tamanho;
            while (!int.TryParse(Console.ReadLine(), out tamanho) || tamanho <= 0)
            {
                Console.Write("Tamanho inválido. Digite um número maior que zero: ");
            }

            Lista lista = new Lista(tamanho);
            int opcao = -1;

            while (opcao != 0)
            {
                Console.WriteLine("\n--- MENU ---");
                Console.WriteLine("1 - Inserir no Início");
                Console.WriteLine("2 - Inserir no Fim");
                Console.WriteLine("3 - Inserir em Posição");
                Console.WriteLine("4 - Remover do Início");
                Console.WriteLine("5 - Remover do Fim");
                Console.WriteLine("6 - Remover de Posição");
                Console.WriteLine("7 - Mostrar Lista");
                Console.WriteLine("8 - Inverter Lista");
                Console.WriteLine("0 - Sair");
                Console.Write("Escolha uma opção: ");

                if (!int.TryParse(Console.ReadLine(), out opcao))
                {
                    Console.WriteLine("Opção inválida.");
                    continue;
                }

                try
                {
                    switch (opcao)
                    {
                        case 1:
                            Console.Write("Digite o valor: ");
                            lista.inserirInicio(int.Parse(Console.ReadLine()));
                            break;
                        case 2:
                            Console.Write("Digite o valor: ");
                            lista.inserirFim(int.Parse(Console.ReadLine()));
                            break;
                        case 3:
                            Console.Write("Digite o valor: ");
                            int val = int.Parse(Console.ReadLine());
                            Console.Write("Digite a posição: ");
                            int pos = int.Parse(Console.ReadLine());
                            lista.inserir(val, pos);
                            break;
                        case 4:
                            Console.WriteLine($"Removido: {lista.removerInicio()}");
                            break;
                        case 5:
                            Console.WriteLine($"Removido: {lista.removerFim()}");
                            break;
                        case 6:
                            Console.Write("Digite a posição: ");
                            Console.WriteLine($"Removido: {lista.Remover(int.Parse(Console.ReadLine()))}");
                            break;
                        case 7:
                            lista.mostrar();
                            break;
                        case 8:
                            lista.Inverter();
                            Console.WriteLine("Lista invertida.");
                            break;
                        case 0:
                            Console.WriteLine("Encerrando...");
                            break;
                        default:
                            Console.WriteLine("Opção inválida!");
                            break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Erro: {ex.Message}");
                }
            }
        }

        class Lista
        {
            private int[] array;
            private int n;
            public Lista()
            {
                inicializar(0);
            }
            public Lista(int tamanho)
            {
                inicializar(tamanho);
            }
            private void inicializar(int tamanho)
            {
                this.array = new int[tamanho];
                this.n = 0;
            }
            public void inserirInicio(int x)
            {
                if (n == array.Length)
                {
                    throw new Exception("Erro!");
                }
                for (int i = n; i > 0; i--)
                {
                    array[i] = array[i - 1];
                }
                array[0] = x;
                n++;
            }
            public void inserirFim(int x)
            {
                if (n == array.Length)
                {
                    throw new Exception("Erro!");
                }
                array[n] = x;
                n++;
            }
            public void inserir(int x, int pos)
            {
                if (n == array.Length)
                {
                    throw new Exception("Erro!");
                }
                else if (pos == 0)
                {
                    inserirInicio(x);
                }
                else if (pos == n)
                {
                    inserirFim(x);
                }
                else
                {
                    for (int i = n; i > pos; i--)
                    {
                        array[i] = array[i - 1];
                    }
                    array[pos] = x;
                    n++;
                }
            }
            public int removerInicio()
            {
                if (n == 0)
                {
                    throw new Exception("Erro!");
                }
                int elemento = array[0];
                for (int i = 0; i < n; i++)
                {
                    array[i] = array[i + 1];
                }
                n--;
                return elemento;
            }
            public int removerFim()
            {
                if (n == 0)
                {
                    throw new Exception("Erro!");
                }
                int elemento = array[n - 1];
                n--;
                return elemento;
            }
            public int Remover(int pos)
            {
                if (n == 0)
                {
                    throw new Exception("Erro!");
                }
                else if (pos < 0 || pos > n)
                {
                    throw new Exception("Digite uma posição valida!");
                }
                else if (pos == 0)
                {
                    return removerInicio();
                }
                else if (pos == n - 1)
                {
                    return removerFim();
                }
                else
                {
                    int elemento = array[pos];
                    for (int i = pos; i < n; i++)
                    {
                        array[i] = array[i + 1];
                    }
                    n--;
                    return elemento;
                }
            }
            public void mostrar()
            {
                Console.WriteLine("=============================");
                for (int i = 0; i < n; i++)
                {
                    Console.WriteLine(array[i]);
                }
                Console.WriteLine("=============================");
            }

            public void Inverter()
            {
                if (n == 0)
                {
                    throw new Exception("Erro!");
                }
                int aux = 0;

                for (int i = 0, j = n-1; i < j; i++, j--)
                {
                    aux = array[i];
                    array[i] = array[j];
                    array[j] = aux;
                }
            }
        }

    }
}