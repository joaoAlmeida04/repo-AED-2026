using System.Diagnostics;
using System.IO;
using System.Text;

namespace lista08
{
    internal class Program
    {
        static void Main(string[] args)
        {
            StreamWriter relatorio = new StreamWriter("C:\\AED2026\\lista08\\lista08\\relatorio\\relatorio.txt", true, Encoding.UTF8);
            int[] arrayOrdenado = new int[1000];
            int[] arrayAleatorio = new int[1000];
            int[] arrayInversamenteOrdenado = new int[1000];

            for (int i = 0; i < arrayOrdenado.Length; i++)
            {
                arrayOrdenado[i] = i;
                arrayInversamenteOrdenado[arrayOrdenado.Length - 1 - i] = i;
            }
            for (int i = 0; i < arrayAleatorio.Length; i++)
            {
                arrayAleatorio[i] = Random.Shared.Next();
            }

            relatorio.WriteLine("Array Ordenado");
            Acionador(arrayOrdenado, relatorio);

            
            relatorio.Close();
        }

        static (long comparacoes, long movimentacoes, double ms) CentralTeste(int[] array, StreamWriter arq)
        {
            int[] copia = (int[])array.Clone();
            long contagemComparacoes =  0;
            long contagemMovimentacoes = 0;
            
            Stopwatch sw = Stopwatch.StartNew();
            SelectionSort(copia, ref contagemComparacoes, ref contagemMovimentacoes, array.Length);
            sw.Stop();

            arq.WriteLine($"Comparações: {contagemComparacoes}");
            arq.WriteLine($"Movimentações: {contagemMovimentacoes}");
            arq.WriteLine($"Tempo de Execução: {sw.Elapsed}");

            return (contagemComparacoes, contagemMovimentacoes, sw.Elapsed.TotalMilliseconds);
        }

        static void SelectionSort(int[] array, ref long comparacoes, ref long movimentacoes, int n)
        {
            for (int i = 0; i < (n - 1); i++)
            {
                int menor = i;
                for (int j = (i + 1); j < n; j++)
                {
                    if (array[menor] > array[j])
                    {
                        menor = j;
                    }
                    comparacoes++;
                }
                int temp = array[menor];
                array[menor] = array[i];
                array[i] = temp;
                movimentacoes += 2;
            }
        }

        static void Acionador(int[] array, StreamWriter arq)
        {
            int contagem = 0;
            double somaTempoExecucao = 0;
            long somaComparacoes = 0;
            long somaMovimentacoes = 0;
            while (contagem < 10)
            {
                arq.WriteLine("===========================================");
                arq.WriteLine($"Inicio de teste, rodada {contagem}");
                var r = CentralTeste(array, arq);
                contagem++;
                somaTempoExecucao += r.ms;
                somaComparacoes += r.comparacoes;
                somaMovimentacoes += r.movimentacoes;
                arq.WriteLine("===========================================");
            }
            double mediaTempoExecucao = somaTempoExecucao / 10.0;
            long mediaComparacoes = somaComparacoes / 10;
            long mediaMovimentacoes = somaMovimentacoes / 10;

            arq.WriteLine($"Media de Comparações: {mediaComparacoes}");
            arq.WriteLine($"Media de Movimentações: {mediaMovimentacoes}");
            arq.WriteLine($"Tempo Medio de Execução: {mediaTempoExecucao}");
            arq.WriteLine("===========================================");
        }
    }
}
