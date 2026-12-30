using System;

namespace MyApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Lista lista = new Lista();

            Console.WriteLine("Inserindo alunos fora de ordem...");

            // Teste 1: Inserindo o primeiro elemento
            lista.InsereOrdenado(new Aluno("Carlos", 1005, 7, 8, 9));
            
            // Teste 2: Inserindo no início (menor matrícula)
            lista.InsereOrdenado(new Aluno("Ana", 1001, 9, 9, 10));
            
            // Teste 3: Inserindo no fim (maior matrícula)
            lista.InsereOrdenado(new Aluno("Zeca", 1010, 6, 7, 6));
            
            // Teste 4: Inserindo no meio
            lista.InsereOrdenado(new Aluno("Maria", 1003, 8, 8, 8));
            
            // Teste 5: Inserindo outro no meio
            lista.InsereOrdenado(new Aluno("Pedro", 1007, 5, 5, 5));

            lista.Mostrar();
        }

        public class Aluno
        {
            public string nome;
            public int matricula;
            public int[] notas = new int[3];

            public Aluno() { }

            public Aluno(string nome, int matricula, int n1, int n2, int n3)
            {
                this.nome = nome;
                this.matricula = matricula;
                this.notas[0] = n1;
                this.notas[1] = n2;
                this.notas[2] = n3;
            }
        }

        // Classe Celula (Nó da lista duplamente encadeada)
        public class Celula
        {
            public Aluno elemento; // Pode usar propriedades (get/set) se preferir, mas deixei como na imagem
            public Celula anterior, proximo;

            public Celula()
            {
                this.elemento = new Aluno();
                this.anterior = null;
                this.proximo = null;
            }

            public Celula(Aluno elemento)
            {
                this.elemento = elemento;
                this.anterior = null;
                this.proximo = null;
            }
        }

        // Classe Lista 
        public class Lista
        {
            private Celula primeiro, ultimo;

            public Lista()
            {
                // Inicialização padrão com nó cabeça (comum em estruturas de dados)
                primeiro = new Celula();
                ultimo = primeiro;
            }

            public void InsereOrdenado(Aluno aluno)
            {
                Celula tmp = new Celula(aluno); //ccelula que sera aclopada
                Celula i = primeiro; //ponteiro auxiliar para chegar na ordem correta
                while (i.proximo != null && aluno.matricula > i.proximo.elemento.matricula)//percorro ate o ultimo ou ate que o proximo seja maior que o que sera inserido
                {
                    i = i.proximo;
                }
                if (i.proximo == null)//se for no fim chama o metodo pronto pra isso
                {
                    InserirFim(aluno);
                }
                else // se nao for so inserir
                {
                    tmp.anterior = i;
                    tmp.proximo = i.proximo;
                    i.proximo.anterior = tmp;
                    i.proximo = tmp;
                    tmp = null;
                    i= null;
                }
            }

            public void InserirFim(Aluno aluno)
            {
                ultimo.proximo = new Celula(aluno);
                ultimo.proximo.anterior = ultimo;
                ultimo = ultimo.proximo;
            }

            public void InserirInicio(Aluno aluno)
            {
                Celula tmp = new Celula(aluno);
                tmp.anterior = primeiro;
                tmp.proximo = primeiro.proximo;
                primeiro.proximo = tmp;
                if (primeiro == ultimo)
                {
                    ultimo = tmp;
                }
                else
                {
                    tmp.proximo.anterior = tmp;
                }
                tmp = null;
            }

            public int Tamanho()
            {
                int tamanho = 0;
                for (Celula i = primeiro.proximo; i != null; i = i.proximo)
                {
                    tamanho++;
                }
                return tamanho;
            }

            // Método auxiliar para testar se a sua inserção funcionou
            public void Mostrar()
            {
                for (Celula i = primeiro.proximo; i != null; i = i.proximo)
                {
                    Console.WriteLine($"Matrícula: {i.elemento.matricula} | Nome: {i.elemento.nome}");
                }
            }
        }
    }
}