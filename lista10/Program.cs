using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;

namespace lista10
{
    internal class Program
    {
        const string PASTA = @"C:\AED2026\lista10";
        const int REPETICOES = 10;
        static readonly int[] TAMANHOS = { 1000, 10000, 50000, 100000, 500000 };

        // Só imprime os vetores na tela se n <= este limite (500000 números não cabem no console)
        const int LIMITE_IMPRESSAO = 1000;

        // Só grava os arquivos de movimentações se n <= este limite.
        // Para n = 500000 cada arquivo passa de centenas de MB. Para gravar todos, use int.MaxValue.
        const int LIMITE_ARQ_MOVIMENTACOES = 50000;

        static long comparacoes;
        static long movimentacoes;
        static bool registrarValores;
        static List<int> valoresMovidos = new List<int>();

        static void Main(string[] args)
        {
            Console.Write("Imprimir vetores antes e depois (apenas n <= 1000)? (s/n): ");
            bool imprimir = Console.ReadLine()?.Trim().ToLower() == "s";

            Directory.CreateDirectory(Path.Combine(PASTA, "movimentacoes"));

            var algoritmos = new (string nome, Action<int[]> ordenar)[]
            {
                ("MergeSort", v => MergeSort(v, 0, v.Length - 1)),
                ("QuickSort", v => QuickSort(v, 0, v.Length - 1)),
                ("HeapSort",  v => HeapSort(v))
            };

            Random rnd = new Random();

            using (StreamWriter sw = new StreamWriter(Path.Combine(PASTA, "relatorio.txt")))
            {
                sw.WriteLine("Metodo;Tipo;Tamanho;Comparacoes(media);Movimentacoes(media);Tempo_ms(media)");

                foreach (int n in TAMANHOS)
                {
                    int[] ordenado = new int[n];
                    int[] aleatorio = new int[n];
                    int[] inverso = new int[n];
                    for (int i = 0; i < n; i++)
                    {
                        ordenado[i] = i;
                        aleatorio[i] = rnd.Next(0, n);
                        inverso[i] = n - i;
                    }

                    foreach (var alg in algoritmos)
                    {
                        Aquecer(alg.ordenar);
                        Medir(alg.nome, alg.ordenar, "ordenado", ordenado, sw, imprimir);
                        Medir(alg.nome, alg.ordenar, "aleatorio", aleatorio, sw, imprimir);
                        Medir(alg.nome, alg.ordenar, "inversamente_ordenado", inverso, sw, imprimir);
                    }
                }
            }

            Console.WriteLine($"Relatório gerado em {PASTA}\\relatorio.txt");
        }

        // Uma execução descartada por algoritmo, para o JIT não entrar no tempo medido
        static void Aquecer(Action<int[]> ordenar)
        {
            int[] v = new int[1000];
            Random r = new Random(1);
            for (int i = 0; i < v.Length; i++) v[i] = r.Next(0, 1000);
            registrarValores = false;
            ordenar(v);
        }

        static void Medir(string metodo, Action<int[]> ordenar, string tipo, int[] original,
                          StreamWriter sw, bool imprimir)
        {
            double somaTempo = 0;
            long somaComp = 0, somaMov = 0;
            int n = original.Length;

            // Repetições cronometradas: só contam, não guardam os valores movidos
            for (int rep = 1; rep <= REPETICOES; rep++)
            {
                int[] v = (int[])original.Clone();
                comparacoes = 0;
                movimentacoes = 0;
                registrarValores = false;

                bool mostrar = imprimir && rep == 1 && n <= LIMITE_IMPRESSAO;
                if (mostrar)
                {
                    Console.WriteLine($"Antes ({metodo}, {tipo}):");
                    ImprimeVetor(v);
                }

                Stopwatch cron = Stopwatch.StartNew();
                ordenar(v);
                cron.Stop();

                if (mostrar)
                {
                    Console.WriteLine($"Depois ({metodo}, {tipo}):");
                    ImprimeVetor(v);
                }

                if (!EstaOrdenado(v))
                    Console.WriteLine($"*** ERRO: {metodo} não ordenou o vetor {tipo} (n={n}) ***");

                double ms = cron.Elapsed.TotalMilliseconds;
                somaTempo += ms;
                somaComp += comparacoes;
                somaMov += movimentacoes;

                Console.WriteLine($"{metodo} | {tipo} | n={n} | exec {rep} | " +
                                  $"{ms:F4} ms | comp={comparacoes} | mov={movimentacoes}");
            }

            sw.WriteLine($"{metodo};{tipo};{n};" +
                         $"{somaComp / (double)REPETICOES:F2};" +
                         $"{somaMov / (double)REPETICOES:F2};" +
                         $"{somaTempo / REPETICOES:F4}");
            sw.Flush();

            // Execução extra, fora do cronômetro, só para gerar o arquivo de movimentações
            if (n <= LIMITE_ARQ_MOVIMENTACOES)
            {
                int[] v = (int[])original.Clone();
                comparacoes = 0;
                movimentacoes = 0;
                valoresMovidos.Clear();
                registrarValores = true;
                ordenar(v);
                registrarValores = false;
                GravarMovimentacoes(metodo, tipo, n);
                valoresMovidos.Clear();
            }
        }

        static void GravarMovimentacoes(string metodo, string tipo, int n)
        {
            string caminho = Path.Combine(PASTA, "movimentacoes", $"mov_{metodo}_{tipo}_{n}.txt");
            using (StreamWriter sw = new StreamWriter(caminho, false, new System.Text.UTF8Encoding(false), 1 << 16))
            {
                for (int i = 0; i < valoresMovidos.Count; i++)
                {
                    sw.Write(i + 1);
                    sw.Write(';');
                    sw.WriteLine(valoresMovidos[i]);
                }
            }
        }

        static void Mover(int valor)
        {
            movimentacoes++;
            if (registrarValores)
                valoresMovidos.Add(valor);
        }

        // Troca = 3 movimentações (tmp = a; a = b; b = tmp)
        static void Trocar(int[] v, int i, int j)
        {
            int tmp = v[i];
            Mover(tmp);
            v[i] = v[j];
            Mover(v[i]);
            v[j] = tmp;
            Mover(v[j]);
        }

        static bool Menor(int a, int b)
        {
            comparacoes++;
            return a < b;
        }

        static bool EstaOrdenado(int[] v)
        {
            for (int i = 1; i < v.Length; i++)
                if (v[i - 1] > v[i]) return false;
            return true;
        }

        static void ImprimeVetor(int[] v)
        {
            for (int i = 0; i < v.Length; i++)
                Console.Write(v[i] + " ");
            Console.WriteLine();
        }

        // ---------------- MergeSort ----------------
        static void MergeSort(int[] v, int esq, int dir)
        {
            if (esq < dir)
            {
                int meio = (esq + dir) / 2;
                MergeSort(v, esq, meio);
                MergeSort(v, meio + 1, dir);
                Intercala(v, esq, meio, dir);
            }
        }

        static void Intercala(int[] v, int esq, int meio, int dir)
        {
            int n1 = meio - esq + 1;
            int n2 = dir - meio;
            int[] v_esq = new int[n1];
            int[] v_dir = new int[n2];

            for (int i = 0; i < n1; i++)
            {
                v_esq[i] = v[esq + i];
                Mover(v_esq[i]);
            }
            for (int j = 0; j < n2; j++)
            {
                v_dir[j] = v[meio + 1 + j];
                Mover(v_dir[j]);
            }

            int cont1 = 0, cont2 = 0;
            int k = esq;

            while (cont1 < n1 && cont2 < n2)
            {
                comparacoes++;
                if (v_esq[cont1] <= v_dir[cont2])
                {
                    v[k] = v_esq[cont1];
                    cont1++;
                }
                else
                {
                    v[k] = v_dir[cont2];
                    cont2++;
                }
                Mover(v[k]);
                k++;
            }
            while (cont1 < n1)
            {
                v[k] = v_esq[cont1];
                Mover(v[k]);
                cont1++;
                k++;
            }
            while (cont2 < n2)
            {
                v[k] = v_dir[cont2];
                Mover(v[k]);
                cont2++;
                k++;
            }
        }

        // ---------------- QuickSort (pivô = elemento do meio) ----------------
        static void QuickSort(int[] v, int esq, int dir)
        {
            int i = esq, j = dir;
            int pivo = v[(esq + dir) / 2];

            while (i <= j)
            {
                while (Menor(v[i], pivo)) i++;
                while (Menor(pivo, v[j])) j--;
                if (i <= j)
                {
                    Trocar(v, i, j);
                    i++;
                    j--;
                }
            }

            if (esq < j) QuickSort(v, esq, j);
            if (i < dir) QuickSort(v, i, dir);
        }

        // ---------------- HeapSort ----------------
        static void HeapSort(int[] v)
        {
            int n = v.Length;

            for (int i = n / 2 - 1; i >= 0; i--)
                Refazer(v, i, n - 1);

            for (int fim = n - 1; fim > 0; fim--)
            {
                Trocar(v, 0, fim);
                Refazer(v, 0, fim - 1);
            }
        }

        static void Refazer(int[] v, int raiz, int fim)
        {
            while (2 * raiz + 1 <= fim)
            {
                int filho = 2 * raiz + 1;
                if (filho < fim && Menor(v[filho], v[filho + 1]))
                    filho++;

                if (Menor(v[raiz], v[filho]))
                {
                    Trocar(v, raiz, filho);
                    raiz = filho;
                }
                else
                {
                    break;
                }
            }
        }
    }
}