using System;

namespace PilhaFlexivel
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Pilha pilha = new Pilha();
       
        }
    }

    class Pilha
    {
        private Celula topo;
        public Pilha()
        {
            topo = null;
        }
        public void Inserir(int x)
        {
            Celula tmp = new Celula(x);
            tmp.Prox = topo;
            topo = tmp;
            tmp = null;
        }
        public int Remover()
        {
            if (topo == null)
            {
                throw new Exception("Erro!");
            }
            Celula tmp = topo;
            int elemento = topo.Elemento;
            topo = topo.Prox;
            tmp.Prox = null;
            tmp = null;
            return elemento;
        }

        public void InverterPilha()
        {
            Pilha p2 = new Pilha();

            while (topo.Prox != null)
            {
                int retorno = Remover();
                p2.Inserir(retorno);
            }

            while (p2.topo.Prox != null)
            {
                int retorno = p2.Remover();
                Inserir(retorno);
            }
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
}