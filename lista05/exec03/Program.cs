using System;

namespace exec03
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<string> contatos = new List<string>();
            bool rodar = true;

            while (rodar)
            {
                Console.WriteLine("================================================");
                Console.WriteLine("1- Acionar novo contato: Nome/Telefone/Email");
                Console.WriteLine("2- Atualizar contato");
                Console.WriteLine("3- Excluir contato da Agenda");
                Console.WriteLine("4- Listar contatos da Agenda");
                Console.WriteLine("5- Encerrar");
                Console.WriteLine("================================================");
                int opcao = int.Parse(Console.ReadLine());
                switch (opcao)
                {
                    case 1:
                        Console.WriteLine("Digite o Nome/Telefone/Email do contato:");
                        string novoContato = Console.ReadLine();
                        contatos.Add(novoContato);
                        break;

                    case 2:
                        ExibirListaContatos(contatos);
                        Console.WriteLine("Digite o id do contato a ser atuazalizado: ");
                        int posicaoAtualizar = int.Parse(Console.ReadLine());
                        contatos.RemoveAt(posicaoAtualizar);
                        Console.WriteLine("Inserir nova informação do contato Nome/Telefone/Endereço: ");
                        string novosDadosContato = Console.ReadLine();
                        contatos.Insert(posicaoAtualizar, novosDadosContato);
                        break;

                    case 3:
                        ExibirListaContatos(contatos);
                        Console.WriteLine("Digite o id do contato a ser excluido: ");
                        int posicaoExcluir = int.Parse(Console.ReadLine());
                        contatos.RemoveAt(posicaoExcluir);
                        break;

                    case 4:
                        ExibirListaContatos(contatos);
                        break;

                    case 5:
                        Console.WriteLine("Adeus!");
                        rodar = false;
                        break;
                }
            }

        }

        static void ExibirListaContatos(List<string> contatos)
        {
            Console.WriteLine("================================================");
            for (int i = 0; i < contatos.Count; i++)
            {
                Console.WriteLine($"{i} - {contatos[i]}");
            }
            Console.WriteLine("================================================");
        }
    }
}