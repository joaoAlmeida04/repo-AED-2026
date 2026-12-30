using System;
using System.Runtime.CompilerServices;

namespace exec02
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /// Cria uma tabela de tamanho 5 com 3 espaços na área de reserva
            Hash tabelaHash = new Hash(areaReserva: 3, tamanhoTabela: 5);
            int opcao = -1;

            while (opcao != 0)
            {
                Console.WriteLine("\n--- MENU TABELA HASH ---");
                Console.WriteLine("1 - Inserir elemento");
                Console.WriteLine("2 - Remover elemento");
                Console.WriteLine("3 - Verificar estado da tabela");
                Console.WriteLine("0 - Sair");
                Console.Write("Escolha uma opção: ");

                if (!int.TryParse(Console.ReadLine(), out opcao))
                {
                    Console.WriteLine("Opção inválida! Digite um número.");
                    continue;
                }

                try
                {
                    switch (opcao)
                    {
                        case 1:
                            Console.Write("Digite o número inteiro positivo para inserir: ");
                            int valInserir = int.Parse(Console.ReadLine());
                            tabelaHash.Insercao(valInserir);
                            Console.WriteLine($"Elemento {valInserir} inserido!");
                            break;

                        case 2:
                            Console.Write("Digite o número para remover: ");
                            int valRemover = int.Parse(Console.ReadLine());
                            tabelaHash.Remocao(valRemover);
                            Console.WriteLine($"Elemento {valRemover} removido!");
                            break;

                        case 3:
                            ImprimirTabela(tabelaHash);
                            break;

                        case 0:
                            Console.WriteLine("Encerrando...");
                            break;

                        default:
                            Console.WriteLine("Opção inexistente.");
                            break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"[Aviso]: {ex.Message}");
                }
            }

            static void ImprimirTabela(Hash h)
            {
                Console.WriteLine("\nEstado atual do vetor:");
                for (int i = 0; i < h.tabela.Length; i++)
                {
                    string area = i < h.tamanhoTabela ? "Principal" : "Reserva  ";
                    string valor = h.tabela[i] == Hash.NULO ? "VAZIO" : h.tabela[i].ToString();
                    Console.WriteLine($"  [{i}] ({area}): {valor}");
                }
            }
        }

        class Hash
        {
            public const int NULO = -1;
            public int[] tabela;
            public int tamanhoTabela;

            public Hash(int tamanhoTabela)
            {
                this.tamanhoTabela = tamanhoTabela;
                tabela = new int[tamanhoTabela];
                for (int i = 0; i < tabela.Length; i++)
                {
                    tabela[i] = NULO; // Preencher com -1 para indicar que está vazio
                }
            }

            public void Insercao(int x)
            {
                int h = CalcHash(x);
                if (tabela[h] == NULO)
                {
                    tabela[h] = x;
                }else if()
                //verifica se ja tem algum numero na posicao dele
                //se sim ReHash e tenta inserir novamente
                //Se nao so insere
            }

            public int Pesquisar(int x)
            {
                int j = CalcHash(x), resp = NULO;
                if (tabela[j] == x)
                {
                    resp = j;
                }
                else if (tabela[j] != NULO)
                {
                    for (int i = 0; i < numeroDeReservas; i++)
                    {
                        if (tabela[tamanhoTabela + i] == x)
                        {
                            resp = tamanhoTabela + i;
                            i = numeroDeReservas;
                        }
                    }
                }
                return resp;
            }

            public int Remocao(int x)
            {
               
            }

            public int CalcHash(int x)
            {
                return x % tamanhoTabela;
            }

            public int Rehash(int x)
            {
                return ++x % tamanhoTabela;
            }
        }
    }
}