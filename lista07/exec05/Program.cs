using System;

namespace exec06
{
    internal class Program
    {
        static void Main(string[] args)
        {
            bool executando = true;
            Fila filaCientifica = new Fila();
            Fila filaMestrado = new Fila();

            while (executando)
            {
                Console.Clear();
                Console.WriteLine("==========================================================================");
                Console.WriteLine("                SISTEMA DE ESPERA DE BOLSAS - MENU                        ");
                Console.WriteLine("==========================================================================");
                Console.WriteLine("1  - Inserir um aluno na fila de espera de bolsas de Iniciação Científica");
                Console.WriteLine("2  - Inserir um aluno na fila de espera de bolsas de Mestrado");
                Console.WriteLine("3  - Remover um aluno da fila de bolsas de Iniciação Científica");
                Console.WriteLine("4  - Remover um aluno da fila de bolsas de Mestrado");
                Console.WriteLine("5  - Mostrar fila de espera de bolsas de Iniciação Científica");
                Console.WriteLine("6  - Mostrar fila de espera de bolsas de Mestrado");
                Console.WriteLine("7  - Pesquisar aluno na fila de espera de bolsas de Iniciação Científica");
                Console.WriteLine("8  - Pesquisar aluno na fila de espera de bolsas de Mestrado");
                Console.WriteLine("9  - Mostrar qual o aluno que está no início da fila de Iniciação Científica");
                Console.WriteLine("10 - Mostrar qual o aluno que está no início da fila de Mestrado");
                Console.WriteLine("11 - Encerrar o programa");
                Console.WriteLine("==========================================================================");
                Console.Write("Escolha uma opção: ");

                if (int.TryParse(Console.ReadLine(), out int opcao))
                {
                    Console.Clear();
                    string nomeAluno;

                    switch (opcao)
                    {
                        case 1:
                            //Inserir um aluno na fila de espera de bolsas de Iniciação Científica"
                            Console.WriteLine("Digite o código do aluno a ser inserido na Iniciação Científica: ");
                            int codigoIC = int.Parse(Console.ReadLine());
                            Console.WriteLine("Digite o nome do aluno a ser inserido na Iniciação Científica: ");
                            string nomeIC = Console.ReadLine();
                            Aluno aluno = new Aluno(codigoIC, nomeIC);
                            filaCientifica.inserir(aluno._codigoUnico);
                            break;

                        case 2:
                            //Inserir um aluno na fila de espera de bolsas de Mestrado
                            Console.WriteLine("Digite o nome e o código do aluno a ser inserido na Iniciação Científica: ");
                            int codigoMes = int.Parse(Console.ReadLine());
                            string nomeMes = Console.ReadLine();
                            Aluno alunoMes = new Aluno(codigoMes, nomeMes);
                            filaMestrado.inserir(alunoMes._codigoUnico);
                            break;

                        case 3:
                            //Remover um aluno da fila de bolsas de Iniciação Científica"
                            int codigoAlunoIcRemovido = filaCientifica.Remover();
                            Console.WriteLine($"Aluno {codigoAlunoIcRemovido} removido!");
                            filaCientifica.Mostrar();
                            break;

                        case 4:
                            //Remover um aluno da fila de bolsas de Mestrado
                            int codigoAlunoMesRemovido = filaMestrado.Remover();
                            Console.WriteLine($"Aluno {codigoAlunoMesRemovido} removido!");
                            filaCientifica.Mostrar();
                            break;

                        case 5:
                            //Mostrar fila de espera de bolsas de Iniciação Científica
                            filaCientifica.Mostrar();
                            break;

                        case 6:
                            // Mostrar fila de espera de bolsas de Mestrado
                            filaMestrado.Mostrar();
                            break;

                        case 7:
                            //Pesquisar aluno na fila de espera de bolsas de Iniciação Científica
                            Console.WriteLine("Digite o codigo do aluno a ser pesquisado: ");
                            int codigoPesquisa = int.Parse(Console.ReadLine());
                            bool resultado = filaCientifica.Pesquisar(codigoPesquisa);
                            Console.WriteLine(resultado ? "O aluno foi encontrado!" : "O aluno não foi encontrado");
                            break;

                        case 8:
                            //Pesquisar aluno na fila de espera de bolsas de Mestrado
                            Console.WriteLine("Digite o codigo do aluno a ser pesquisado: ");
                            int codigoPesquisaMes = int.Parse(Console.ReadLine());
                            bool resultadoMes = filaCientifica.Pesquisar(codigoPesquisaMes);
                            Console.WriteLine(resultadoMes ? "O aluno foi encontrado!" : "O aluno não foi encontrado");
                            break;

                        case 9:
                            //Mostrar qual o aluno que está no início da fila de Iniciação Científica
                            int codigoPrimeiroIC = filaCientifica.ConsultarPrimeiro();
                            Console.WriteLine($"O primeiro da fila é o aluno de código: {codigoPrimeiroIC}");
                            break;

                        case 10:
                           //Mostrar qual o aluno que está no início da fila de Mestrado
                            int codigoPrimeiroMes = filaMestrado.ConsultarPrimeiro();
                            Console.WriteLine($"O primeiro da fila é o aluno de código: {codigoPrimeiroMes}");
                            break;

                        case 11:
                            Console.WriteLine("Adeus!");
                            executando = false;
                            break;

                        default:
                            Console.WriteLine("Opção inválida. Tente novamente.");
                            break;
                    }
                }
                else
                {
                    Console.WriteLine("Entrada inválida. Digite um número válido.");
                }

                if (executando)
                {
                    Console.WriteLine("\nPressione qualquer tecla para voltar ao menu...");
                    Console.ReadKey();
                }
            }
        }

        class Aluno
        {
            int codigoUnico;
            string nome;

            public Aluno(int codigo, string nome)
            {
                this.codigoUnico = codigo;
                this.nome = nome;
            }

            public int _codigoUnico
            {
                get { return codigoUnico; }
                set { codigoUnico = value; }
            }

            public string _nome
            {
                get { return nome; }
                set { nome = value; }
            }
        }

        class Fila
        {
            int[] array;
            int primeiro, ultimo;

            public Fila()
            {
                Inicializar(5);
            }

            public Fila(int tamanho)
            {
                Inicializar(tamanho);
            }

            private void Inicializar(int tamanho)
            {
                this.array = new int[tamanho];
                primeiro = ultimo = 0;
            }

            public void inserir(int x)
            {
                if (ultimo == array.Length)
                {
                    throw new Exception("Erro!");
                }
                array[ultimo] = x;
                ultimo = (ultimo + 1) % array.Length;
            }
            public int Remover()
            {
                if (ultimo == primeiro)
                {
                    throw new Exception("Erro!");
                }
                int elemento = array[primeiro];
                primeiro = (primeiro + 1) % array.Length;
                return elemento;
            }
            public void Mostrar()
            {
                Console.WriteLine("============================================");
                for (int i = primeiro; i < ultimo; i++)
                {
                    Console.WriteLine($"{array[i]}");
                }
                Console.WriteLine("============================================");
            }

            public bool Pesquisar(int codigo)
            {
                for (int i = primeiro; i < ultimo; i++)
                {
                    if (codigo == array[i])
                    {
                        return true;
                    }
                }
                return false;
            }

            public int ConsultarPrimeiro()
            {
                if (ultimo == primeiro)
                {
                    throw new Exception("Erro!");
                }
                int elemento = array[primeiro];
                return elemento;
            }
        }
    }

}