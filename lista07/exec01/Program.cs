using System;

namespace exec01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Lista listaFilmes = new Lista(8);

            int opcao = 0;

            do
            {
                Console.Clear();
                Console.WriteLine("=== GERENCIADOR DE FILMES ===");
                Console.WriteLine("1 - Inserir um filme no final da lista");
                Console.WriteLine("2 - Inserir um filme em uma posição específica da lista");
                Console.WriteLine("3 - Remover um filme da lista");
                Console.WriteLine("4 - Remover um filme em uma posição específica da lista");
                Console.WriteLine("5 - Pesquisar se um filme consta na lista");
                Console.WriteLine("6 - Listar todos os filmes da lista");
                Console.WriteLine("7 - Inverter a ordem dos filmes presentes na lista");
                Console.WriteLine("8 - Encerrar o programa");
                Console.WriteLine("=============================");
                Console.Write("Opção: ");

                if (int.TryParse(Console.ReadLine(), out opcao))
                {
                    Console.Clear();
                    switch (opcao)
                    {
                        case 1:
                            Console.WriteLine("Digite o nome do filme que será inserido no final: ");
                            string filmeInserirFinal = Console.ReadLine();
                            listaFilmes.InserirFinal(filmeInserirFinal);
                            Console.WriteLine("Filme Inserido com sucesso! ");
                            listaFilmes.ExibirLista();
                            break;
                        case 2:
                            //Inserir um filme em uma posição específica da lista
                            Console.WriteLine("Digite o nome do filme a ser inserido: ");
                            string filmePorPosicao = Console.ReadLine();
                            Console.WriteLine("Digite a posição do filme a ser inserido: ");
                            int posicao = int.Parse(Console.ReadLine());
                            listaFilmes.InserirFilmeNaPosicao(filmePorPosicao, posicao);
                            break;
                        case 3: // Remover um filme da lista pelo nome
                            Console.WriteLine("Digite o nome do filme a ser removido: ");
                            string filmeARemover = Console.ReadLine();
                            listaFilmes.RemoverFilme(filmeARemover);
                            listaFilmes.ExibirLista();
                            break;
                        case 4: //remover um filme em uma posição específica da lista
                            Console.WriteLine("Digite a posição do filme a ser inserido: ");
                            int posicaoARemover = int.Parse(Console.ReadLine());
                            listaFilmes.RemoverFilmeNaPosicao(posicaoARemover);
                            Console.WriteLine("Filme removido!");
                            listaFilmes.ExibirLista();
                            break;
                        case 5://Pesquisar se um filme consta na lista
                            Console.WriteLine("Digite o nome do filme a ser pesquisado: ");
                            string filmePesquisado = Console.ReadLine();
                            bool resultado = listaFilmes.PesquisarFilme(filmePesquisado);
                            Console.WriteLine(resultado ? "Filme encontrado!" : "Filme não consta na lista");
                            break;
                        case 6://Listar todos os filmes da lista
                            listaFilmes.ExibirLista();
                            break;
                        case 7: //Inverter a ordem dos filmes presentes na lista
                            listaFilmes.InverterLista();
                            listaFilmes.ExibirLista();
                            break;
                        case 8:
                            Console.WriteLine("Programa encerrado.");
                            break;
                        default:
                            Console.WriteLine("Opção inválida! Tente novamente.");
                            break;
                    }
                }
                else
                {
                    Console.WriteLine("Entrada inválida! Por favor, digite um número.");

                }

            } while (opcao != 8);
        }

        public class Lista
        {
            private string[] array;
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
                this.array = new string[tamanho];
                this.n = 0;
            }

            public void InserirInicio(string filme)
            {
                if (n == array.Length)
                {
                    throw new Exception("Erro!");
                }
                for (int i = n; i <= 0; i++)
                {
                    array[i] = array[i - 1];
                }
                array[0] = filme;
                n = n + 1;
            }
            public void InserirFinal(string filme)
            {
                if (n == array.Length - 1)
                {
                    throw new Exception("Erro!");
                }
                array[n] = filme;
                n = n + 1;
            }

            public void InserirFilmeNaPosicao(string filme, int posicao)
            {
                if (n == array.Length)
                {
                    throw new Exception("Erro!");
                }
                for (int i = n; i < posicao; i++)
                {
                    array[i] = array[i - 1];
                }
                array[posicao] = filme;
                n = n + 1;
            }

            public void RemoverFilme(string filme) //remove o filme por nome 
            {
                bool encontrado = false;
                for (int i = 0; i < n; i++)
                {
                    if (array[i].Equals(filme))
                    {
                        RemoverFilmeNaPosicao(i);
                        encontrado = true;
                    }
                }
                Console.WriteLine(encontrado ? "Filme removido!" : "Filme não encontrado.");
            }

            public string RemoverFilmeNaPosicao(int posicao)
            {
                string filmeremovido = array[posicao];
                for (int i = posicao; i < n - 1; i++)
                {
                    array[i] = array[i + 1];
                }
                n = n - 1;
                return filmeremovido;
            }
            public string RemoverNoFinal()
            {
                if (n == 0)
                {
                    throw new Exception("Erro!");
                }
                n = n - 1;
                return array[n];
            }
            public string RemoverInicio()
            {
                if (n == 0)
                {
                    throw new Exception("Erro!");
                }
                string aux = array[0];
                for (int i = 0; i < n; i++)
                {
                    array[i] = array[i - 1];
                }
                return aux;
            }

            public bool PesquisarFilme(string filme)
            {
                if (n == 0)
                {
                    throw new Exception("Erro!");
                }
                bool achou = false;
                for (int i = 0; i < n - 1; i++)
                {
                    if (array[i].Equals(filme))
                    {
                        achou = true;
                    }
                }
                return achou;
            }

            public void InverterLista()
            {
                for (int i = 0; i < n-1; i++)
                {
                    Console.WriteLine($"{i} - {array[i]}");
                }
            }

            public void ExibirLista()
            {
                Console.WriteLine("===========================================");
                for (int i = 0; i < n; i++)
                {
                    Console.WriteLine($"{i} - {array[i]}");
                }
                Console.WriteLine("===========================================");
            }
        }

    }
}