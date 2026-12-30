using System;

namespace exec01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<string> filmes = new List<string>();
            bool rodando = true;

            while (rodando)
            {
                Console.WriteLine("\n========== MENU DE FILMES ==========");
                Console.WriteLine("1 - Inserir um filme no final da lista");
                Console.WriteLine("2 - Inserir um filme em uma posição específica da lista");
                Console.WriteLine("3 - Remover um filme da lista");
                Console.WriteLine("4 - Remover um filme em uma posição específica da lista");
                Console.WriteLine("5 - Pesquisar se um filme consta na lista");
                Console.WriteLine("6 - Listar todos os filmes da lista");
                Console.WriteLine("7 - Inverter a ordem dos filmes presentes na lista");
                Console.WriteLine("8 - Ordenar a lista de filmes");
                Console.WriteLine("9 - Encerrar o programa");
                Console.Write("Escolha uma opção: ");

                string opcao = Console.ReadLine();
                Console.WriteLine();

                switch (opcao)
                {
                    case "1":
                        Console.Write("Digite o nome do filme: ");
                        string nome = Console.ReadLine();
                        filmes.Add(nome);
                        break;

                    case "2":
                    //Inserir um filme em uma posição específica da lista
                        Console.Write("Digite o nome do filme: ");
                        nome = Console.ReadLine();
                        Console.Write($"Digite a posição em que o filme sera inserido: (Lembrando que a lista tem {filmes.Count}) posições começando do zero!");
                        int posicao = int.Parse(Console.ReadLine());
                        filmes.Insert(posicao, nome);
                        break;

                    case "3":
                        Console.Write("Digite o nome do filme que será removido: ");
                        nome = Console.ReadLine();
                        filmes.Remove(nome);
                        Console.WriteLine("Filme removido!");
                        break;

                    case "4":
                        //Remover um filme em uma posição específica da lista
                        Console.WriteLine("Digite a posição do filme que sera removido: ");
                        int posicaoRemover = int.Parse(Console.ReadLine());
                        filmes.RemoveAt(posicaoRemover);
                        Console.WriteLine($"Filme removido da posição {posicaoRemover}");
                        break;

                    case "5":
                        //Pesquisar se um filme consta na lista
                        Console.WriteLine("Digite o filme a ser procurado: ");
                        nome = Console.ReadLine();
                        if (filmes.Contains(nome)) Console.WriteLine("Filme encontrado!");
                        else
                        {
                            Console.WriteLine("Filme não encontrado.");
                        }
                        break;

                    case "6":
                        ///6 - Listar todos os filmes da lista
                        ExibirElementosDaLista(filmes);
                        break;

                    case "7":
                        //Inverter a ordem dos filmes presentes na lista"
                        filmes.Reverse();
                        Console.WriteLine("Lista invertida!");
                        ExibirElementosDaLista(filmes);
                        break;

                    case "8":
                        //Ordenar a lista de filmes
                        filmes.Sort();
                        Console.WriteLine("Lista ordenada!");
                        ExibirElementosDaLista(filmes);
                        break;

                    case "9":
                        //Encerrar o programa
                        Console.WriteLine("Adeus!");
                        rodando = false;
                        break;

                }
            }
        }
        static void ExibirElementosDaLista(List<string> filmes)
        {
            foreach (string f in filmes)
            {
                Console.WriteLine(f);
            }
        }

    }

}