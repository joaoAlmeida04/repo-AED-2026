using System;
using System.Collections.Generic;

namespace exec06
{
    class Program
    {
        static void Main(string[] args)
        {
            Queue<int> AlunosIniciacaoCientifica = new Queue<int>();
            Queue<int> AlunosBolsaMestrado = new Queue<int>();

            bool rodar = true;

            while (rodar)
            {
                Console.WriteLine("===============================================================================");
                Console.WriteLine(" 1 - Inserir aluno na fila de bolsas de Iniciação Científica");
                Console.WriteLine(" 2 - Inserir aluno na fila de bolsas de Mestrado");
                Console.WriteLine(" 3 - Remover aluno da fila de bolsas de Iniciação Científica");
                Console.WriteLine(" 4 - Remover aluno da fila de bolsas de Mestrado");
                Console.WriteLine(" 5 - Mostrar fila de espera de bolsas de Iniciação Científica");
                Console.WriteLine(" 6 - Mostrar fila de espera de bolsas de Mestrado");
                Console.WriteLine(" 7 - Pesquisar aluno na fila de bolsas de Iniciação Científica");
                Console.WriteLine(" 8 - Pesquisar aluno na fila de bolsas de Mestrado");
                Console.WriteLine(" 9 - Mostrar primeiro aluno da fila de Iniciação Científica");
                Console.WriteLine("10 - Mostrar primeiro aluno da fila de Mestrado");
                Console.WriteLine("11 - Encerrar o programa");
                Console.WriteLine("===============================================================================");
                Console.Write("Opção: ");
                int opcao = int.Parse(Console.ReadLine());

                switch (opcao)
                {
                    case 1:
                        // Inserir um aluno na fila de espera de bolsas de Iniciação Científica
                        AlunosIniciacaoCientifica.Enqueue(CriarAluno().CodigoDoAluno);
                        break;
                    case 2:
                        // Inserir aluno na fila de bolsas de Mestrado
                        AlunosBolsaMestrado.Enqueue(CriarAluno().CodigoDoAluno);
                        break;
                    case 3:
                        //Remover aluno da fila de bolsas de Iniciação Científica
                        ExibirFila(AlunosIniciacaoCientifica);
                        Console.WriteLine("Digite o código do Aluno que sera removido: ");
                        int codidoRemover = int.Parse(Console.ReadLine());
                        RemoverAluno(AlunosIniciacaoCientifica, codidoRemover);
                        break;
                    case 4:
                        //Remover aluno da fila de bolsas de Mestrado
                        ExibirFila(AlunosBolsaMestrado);
                        Console.WriteLine("Digite o código do Aluno que sera removido: ");
                        codidoRemover = int.Parse(Console.ReadLine());
                        RemoverAluno(AlunosBolsaMestrado, codidoRemover);
                        break;
                    case 5:
                        //Mostrar fila de espera de bolsas de Iniciação Científica
                        ExibirFila(AlunosIniciacaoCientifica);
                        break;
                    case 6:
                        //Mostrar fila de espera de bolsas de Mestrado
                        ExibirFila(AlunosBolsaMestrado);
                        break;
                    case 7:
                        //Pesquisar aluno na fila de bolsas de Iniciação Científica"
                        Console.WriteLine("Digite o código do Aluno que sera pesquisado: ");
                        int codigoPesquisar = int.Parse(Console.ReadLine());
                        PesquisarAluno(AlunosIniciacaoCientifica, codigoPesquisar);

                        break;
                    case 8:
                        Console.WriteLine("Digite o código do Aluno que sera pesquisado: ");
                        codigoPesquisar = int.Parse(Console.ReadLine());
                        PesquisarAluno(AlunosBolsaMestrado, codigoPesquisar);
                        break;
                    case 9:
                        //Mostrar qual o aluno que está no início da fila de espera de bolsas de Iniciação Científica 
                        Console.WriteLine($"O Aluno que está no topo da lista possui o código: {AlunosIniciacaoCientifica.Peek()}");
                        break;
                    case 10:
                        //- Mostrar qual o aluno que está no início da fila de espera de bolsas de Mestrado
                        Console.WriteLine($"O Aluno que está no topo da lista possui o código: {AlunosBolsaMestrado.Peek()}");

                        break;
                    case 11:
                        Console.WriteLine("Adeus!");
                        rodar = false;
                        break;
                }
            }
        }

        static Aluno CriarAluno()
        {
            Console.WriteLine("Digite o nome do novo Aluno: ");
            string nome = Console.ReadLine();
            Console.WriteLine("Digite o Código Único do novo Aluno: ");
            int codigo = int.Parse(Console.ReadLine());

            Aluno a = new Aluno(nome, codigo);
            return a;
        }
        static Queue<int> RemoverAluno(Queue<int> fila, int codigoAlunoARemover)
        {
            int[] filaEmArray = new int[fila.Count];
            filaEmArray = fila.ToArray();
            fila.Clear();
            for (int i = 0; i < filaEmArray.Length; i++)
            {
                if (filaEmArray[i] != codigoAlunoARemover)
                {
                    fila.Enqueue(filaEmArray[i]);
                }
            }
            return fila;
        }

        static void ExibirFila(Queue<int> fila)
        {
            Console.WriteLine("===============================================================================");

            foreach (int codigo in fila)
            {
                Console.WriteLine(codigo);
            }
            Console.WriteLine("===============================================================================");
        }

        static void PesquisarAluno(Queue<int> fila, int codigo)
        {
            bool contem = fila.Contains(codigo);
            if (contem)
            {
                Console.WriteLine("Aluno o aluno consta na fila!");
            }
            else
            {
                Console.WriteLine("Aluno não encontrado.");
            }
        }
    }

    class Aluno
    {
        public string Nome { get; set; }
        public int CodigoDoAluno { get; set; }

        public Aluno(string nome, int codigo)
        {
            this.Nome = nome;
            this.CodigoDoAluno = codigo;
        }
    }
}