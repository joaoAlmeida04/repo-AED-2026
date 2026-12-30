using System;

namespace RevisaoListaFlexivel
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello World!");
        }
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

    class Celula
    {
        private int elemento;
        private Celula prox;
        public Celula(int elemento)
        {
            this.elemento = elemento;
            this.prox = null;
        }
        public Celula()
        {
            this.elemento = 0;
            this.prox = null;
        }
        public Celula Prox
        {
            get { return prox; }
            set { prox = value; }
        }
        public int Elemento
        {
            get { return elemento; }
            set { elemento = value; }
        }
    }

    class Lista
    {
        private Celula primeiro, ultimo;
        public Lista()
        {
            primeiro = new Celula();
            ultimo = primeiro;
        }

        public Lista Uniao(Lista l1, Lista l2)
        {
            Lista l3 = new Lista();
            //preenche a L3 com a L1
            //compara o elemento da L2 para ver se ja tem
            //caso tiver pula pro proximo
            //caso nao tenha adicione
            Celula i = l1.primeiro;
            while (true)
            {
                l3.InserirFim(l1.i);
            }
        }
        public void InserirFim(Aluno aluno)
        {
            ultimo.Prox = new Celula(aluno.matricula);
            ultimo = ultimo.Prox;
        }

        public void InserirInicio(Aluno aluno)
        {
            Celula tmp = new Celula(aluno.matricula);
            tmp.Prox = primeiro.Prox;
            primeiro.Prox = tmp;
            if (primeiro == ultimo)
            {
                ultimo = tmp;
            }
            tmp = null;
        }

        // Método auxiliar para testar se a sua inserção funcionou
        public void Mostrar()
        {
            for (Celula i = primeiro.Prox; i != null; i = i.Prox)
            {
                Console.WriteLine($"Matrícula: {i.Elemento}");
            }
        }
      
    }

}