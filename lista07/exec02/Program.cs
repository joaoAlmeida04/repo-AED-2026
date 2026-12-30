using System;
using System.ComponentModel.DataAnnotations;

namespace exec02
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Lista lista = new Lista(5);
            lista.InserirNumeroNaLista(5, 0);
            lista.InserirNumeroNaLista(6, 1);
            lista.InserirNumeroNaLista(3, 2);
            lista.InserirNumeroNaLista(2, 3);
            bool executando = true;

            while (executando)
            {
                Console.Clear();
                Console.WriteLine("==================================================");
                Console.WriteLine("          GERENCIADOR DE LISTA DE NÚMEROS         ");
                Console.WriteLine("==================================================");
                Console.WriteLine("1. Inserir número na lista");
                Console.WriteLine("2. Verificar se um número está na lista");
                Console.WriteLine("3. Exibir a soma de todos os números");
                Console.WriteLine("4. Exibir o maior número");
                Console.WriteLine("5. Exibir o menor número");
                Console.WriteLine("6. Remover todos os números pares");
                Console.WriteLine("7. Exibir os números atuais da lista");
                Console.WriteLine("8. Inverter os elementos da lista");
                Console.WriteLine("9. Encerrar o programa");
                Console.WriteLine("==================================================");
                Console.Write("Escolha uma opção (1-9): ");

                string opcao = Console.ReadLine();

                Console.Clear();
                switch (opcao)
                {
                    case "1":
                        Console.WriteLine("Informe o número a ser inserido: ");
                        int numero = int.Parse(Console.ReadLine());
                        Console.WriteLine("Informe a posição em que o número será inserido: ");
                        int posicao = int.Parse(Console.ReadLine());
                        lista.InserirNumeroNaLista(numero, posicao);
                        break;
                    case "2":
                        Console.WriteLine("Informe o número a ser pesquisado: ");
                        numero = int.Parse(Console.ReadLine());
                        bool resultado = lista.VerificarSePossuiNumero(numero);
                        Console.WriteLine(resultado ? "O número está na lista!" : "O número não está na lista!");
                        break;
                    case "3":
                        int somaNumeros = lista.SomaNumerosDaLista();
                        Console.WriteLine($"A soma dos números da lista é: {somaNumeros}");
                        break;
                    case "4":
                        int maior = lista.MaiorNumeroLista();
                        Console.WriteLine($"Esse é o maior número da lista: {maior}");
                        break;
                    case "5":
                        int menor = lista.MenorNumeroLista();
                        Console.WriteLine($"Esse é o maior número da lista: {menor}");
                        break;
                    case "6":
                        lista.RemoverPares();
                        Console.WriteLine("Pares removidos!");
                        lista.MostrarNumeros();
                        break;
                    case "7":
                        lista.MostrarNumeros();
                        break;
                    case "8":
                        lista.Inverter();
                        lista.MostrarNumeros();
                        break;
                    case "9":
                        executando = false;
                        Console.WriteLine("Programa encerrado.");
                        break;
                    default:
                        Console.WriteLine("Opção inválida! Tente novamente.");
                        break;
                }

                if (executando)
                {
                    Console.WriteLine("\nPressione qualquer tecla para voltar ao menu...");
                    Console.ReadKey();
                }
            }
        }

        public class Lista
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
            }

            //1- Insira um número na lista 
            public void InserirNumeroNaLista(int numero, int posicao)
            {
                if (n >= array.Length || posicao < 0)
                {
                    throw new Exception("Erro!");
                }
                if (posicao == 0)
                {
                    InserirNumeroInicio(numero);
                }
                else if (posicao == n)
                {
                    InserirNumeroFinal(numero);
                }
                else
                {
                    for (int i = n; i < posicao; i++)
                    {
                        array[i] = array[i - 1];
                    }
                    array[posicao] = numero;
                    n = n + 1;
                }
            }

            public void InserirNumeroInicio(int numero)
            {
                if (n >= array.Length)
                {
                    throw new Exception("Erro!");
                }
                for (int i = n; i > 0; i++)
                {
                    array[i] = array[i - 1];
                }

                array[0] = numero;
                n = n + 1;
            }

            public void InserirNumeroFinal(int numero)
            {
                if (n >= array.Length)
                {
                    throw new Exception("Erro!");
                }
                array[n] = numero;
                n = n + 1;
            }

            //2 - Verifica se um número se encontra na lista 
            public bool VerificarSePossuiNumero(int numero)
            {
                if (n == 0)
                {
                    throw new Exception("Erro!");
                }
                bool resultado = false;
                for (int i = 0; i < n; i++)
                {
                    if (array[i] == numero)
                    {
                        resultado = true;
                    }
                }
                return resultado;
            }

            //3 - Exiba a soma de todos os números na lista 
            public int SomaNumerosDaLista()
            {
                int soma = 0;

                for (int i = 0; i < n; i++)
                {
                    soma += array[i];
                }
                return soma;
            }

            //4 - Exiba o maior número na lista 
            public int MaiorNumeroLista()
            {
                int maior = array[0];

                for (int i = 1; i < n; i++)
                {
                    if (array[i] > maior)
                    {
                        maior = array[i];
                    }
                }
                return maior;
            }

            //5 - Exiba o menor número na lista 
            public int MenorNumeroLista()
            {
                int menor = array[0];

                for (int i = 1; i < n; i++)
                {
                    if (array[i] < menor)
                    {
                        menor = array[i];
                    }
                }
                return menor;
            }

            //6 - Remova todos os números pares da lista 
            public void RemoverPares()
            {
                for (int i = 0; i < n; i++)
                {
                    if (array[i] % 2 == 0)
                    {
                        RemoverPorPosicao(i);
                    }
                }
            }

            public int RemoverNoFinal()
            {
                if (n == 0)
                {
                    throw new Exception("Erro!");
                }
                n = n - 1;
                return array[n];
            }
            public int RemoverInicio()
            {
                if (n == 0)
                {
                    throw new Exception("Erro!");
                }
                int aux = array[0];
                for (int i = 0; i < n; i++)
                {
                    array[i] = array[i - 1];
                }
                return aux;
            }

            public int RemoverPorPosicao(int posicao)
            {
                if (n == 0)
                {
                    throw new Exception("Erro!");
                }
                int numeroRemovido = array[posicao];
                for (int i = posicao; i < n -1; i++)
                {
                    array[i] = array[i + 1];
                }
                n = n - 1;
                return numeroRemovido;
            }

            //7 - Exiba os números que estão na lista, após a remoção dos números pares 
            public void MostrarNumeros()
            {
                Console.WriteLine("==================================================");
                for (int i = 0; i < n; i++)
                {
                    Console.WriteLine($"{i} - {array[i]}");
                }
                Console.WriteLine("==================================================");
            }

            public void Inverter()
            {
                int aux;
                for (int i = 0; i <= n / 2; i++)
                {
                    for (int j = n; j >= n / 2; j--)
                    {
                        aux = array[i];
                        array[i] = array[j];
                        array[j] = aux;
                    }
                }
            }
        }
    }
}