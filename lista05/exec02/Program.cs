using System;

namespace exec02
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<int> lista = new List<int>();
            bool rodar = true;

            while (rodar)
            {
                Console.WriteLine("============================MENU=============================");
                Console.WriteLine("1- Insira um número na lista ");
                Console.WriteLine("2 - Verifica se um número se encontra na lista ");
                Console.WriteLine("3 - Exiba a soma de todos os números na lista");
                Console.WriteLine("4 - Exiba o maior número na lista ");
                Console.WriteLine("5 - Exiba o menor número na lista ");
                Console.WriteLine("6 - Remova todos os números pares da lista ");
                Console.WriteLine("7 - Exiba os números que estão na lista, após a remoção dos números pares ");
                Console.WriteLine("8 - Inverta os elementos da lista ");
                Console.WriteLine("9 - Encerre o programa");                
                Console.WriteLine("=============================================================");
                int opcao = int.Parse(Console.ReadLine());
                switch (opcao)
                {
                    case 1:
                       //Insira um número na lista
                       Console.WriteLine("Digite o numero que será inserido: ");
                       int numero = int.Parse(Console.ReadLine());
                       lista.Add(numero);
                       Console.WriteLine("Numero inserido!");
                    break;

                    case 2:
                    // Verifica se um número se encontra na lista 
                     Console.WriteLine("Digite o numero que será pesquisado: ");
                     numero = int.Parse(Console.ReadLine());
                     bool contem = lista.Contains(numero);
                     if (contem) Console.WriteLine($"A lista contém o número {numero}!");
                        else
                        {
                            Console.WriteLine("Número não encontrado.");
                        }
                    break;

                    case 3:
                        //Exiba a soma de todos os números na lista 
                        int[] listaEmVetor;
                        listaEmVetor = lista.ToArray();
                        int soma=0;
                        for (int i = 0; i < listaEmVetor.Length; i++)
                        {
                            soma += listaEmVetor[i];
                        }
                        Console.WriteLine($"A soma de todos os items da lista é: {soma}");
                    break;

                    case 4:
                    //- Exiba o maior número na lista 
                        lista.Sort();
                        listaEmVetor = lista.ToArray();
                        int maior = listaEmVetor[listaEmVetor.Length -1];
                        Console.WriteLine($"O maior elemento da lista é: {maior}");
                    break;

                    case 5:
                        //- Exiba o menor número na lista
                        lista.Sort();
                        listaEmVetor = lista.ToArray();
                        int menor = listaEmVetor[0];
                        Console.WriteLine($"O maior elemento da lista é: {menor}");
                    break;

                    case 6:
                        //Remova todos os números pares da lista 
                        for (int i = 0; i < lista.Count; i++)
                        {
                            if (lista[i] % 2 == 0)
                            {
                                lista.RemoveAt(i);
                            }
                        }
                        Console.WriteLine("Pares removidos!");
                        ExibirLista(lista);
                    break;    

                    case 7:
                        // Exiba os números que estão na lista, após a remoção dos números pares 
                        Console.WriteLine("=============================================================");
                        ExibirLista(lista);
                    break;

                    case 8:
                        //Inverta os elementos da lista
                        lista.Reverse();
                        Console.WriteLine("Lista invertida!");
                        ExibirLista(lista);
                    break;

                    case 9:
                    Console.WriteLine("Adeus!");
                    rodar = false;
                    break; 
                }
            }    
        }

        static void  ExibirLista(List<int> lista)
        {
          foreach (int i in lista)
          {
            Console.WriteLine(i);
          }  
        }
    }
}