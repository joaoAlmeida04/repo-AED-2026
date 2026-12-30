using System;

namespace exec08
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Queue<string> filaAtendimento = new Queue<string>();
            bool rodar = true;

            while (rodar)
            {
                Console.WriteLine("====================================================");
                Console.WriteLine("1- Adicionar cliente a fila");
                Console.WriteLine("2- Atender próximo da fila");
                Console.WriteLine("3- Exibir número de clientes na fila");
                Console.WriteLine("4- Exibir próximo cliente a ser atendido");
                Console.WriteLine("5- Encerrar");
                Console.WriteLine("====================================================");
                int opcao = int.Parse(Console.ReadLine());
                switch (opcao)
                {
                    case 1:
                        Console.WriteLine("Digite o nome do cliente");
                        string nome = Console.ReadLine();
                        filaAtendimento.Enqueue(nome);
                        break;

                    case 2:
                        string proximoASerAtendido = filaAtendimento.Dequeue();
                        Console.WriteLine($"Chegou sua vez {proximoASerAtendido}");
                        break;
                    
                    case 3:
                    Console.WriteLine($"Existem {filaAtendimento.Count} atendimentos pendentes");       
                    break;

                    case 4:
                        proximoASerAtendido = filaAtendimento.Peek();
                        Console.WriteLine($"Próximo cliente: {proximoASerAtendido}");
                    break;

                    case 5:
                        Console.WriteLine("Adeus!");
                        rodar = false;
                    break;
                }
            }
        }
    }
}