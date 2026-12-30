using System;
using System.IO;
using System.Text;

namespace exec06
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string linha;
            try
            {
                //Abre arquivo para leitura
                StreamReader arq = new StreamReader("C:\aED2026\arquivoTxt\aula Prática - Collections2-1.txt", Encoding.UTF8);
                arq.
                arq.Close(); //Fecha o arquivo
                Console.ReadLine();
            }
            catch (Exception e)
            {
                Console.WriteLine("Exception: " + e.Message);
            }
        }
    }
}