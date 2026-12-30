using System;

namespace exec01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello World!");
        }

        static int LetraA(int n)
        {
            int a = 5;
            int b = 10;
            int count = 0;
            //5n + 4n3 
            for (int i = n; i > 0; i--)
            {
                a *= b; count ++;
                a *= b; count ++;
                a *= b; count ++;
                a *= b; count ++;
                a *= b; count ++;
            }
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++)
                {
                    for (int k = 0; k < n; k++)
                    {
                        a *= b; count ++;
                        a *= b; count ++;
                        a *= b; count ++;
                        a *= b; count ++;
                    }
                }
            }
            return count;
        }

        static int LetraB(int n)
        {
            int a = 5;
            int b = 10;
            int count =0;
            //9n4 + 5n2 + n/2
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++)
                {
                    for (int l = 0; l < n; l++)
                    {
                        for (int k = 0; k < n; k++)
                        {
                            a *= b; count ++;
                            a *= b; count ++;
                            a *= b; count ++;
                            a *= b; count ++;
                            a *= b; count ++;
                            a *= b; count ++;
                            a *= b; count ++;
                            a *= b; count ++;
                            a *= b; count ++;
                        }
                    }
                }
            }
            for (int i = 0; i < n; i++)
            {
                for (int k = 0; k < n; k++)
                {
                    a *= b; count ++;
                    a *= b; count ++;
                    a *= b; count ++;
                    a *= b; count ++;
                    a *= b; count ++;
                }
            }

            for (int i = 0; i < n; i+=2)
            {
                a *= b; count ++;
            }
            return count;
        }
    
        static int LetraC(int n)
        {
            int a = 5;
            int b = 10;
            int count = 0;
            //4n3 + 2 
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++)
                {
                    for (int k = 0; k < n; k++)
                    {
                        a *= b;
                        count ++;
                    }
                }
            }
            a *= b;
            a *= b;
            count += 2;
            return count;
        }
    
        static int LetraD(int n)
        {
            int a=1;
            int count = 0;
            //lg(n) + n2 
            for (int i = n; i > 1; i/=2)
            {
                a *=2;count++;
            }
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++)
                {
                    a*= 2; count++;
                }
            }

            return count;
        }
    
        static int LetraE(int n)
        {
            //3lg(n) + lg(n) 
            int a=1;
            int count = 0;
            for (int i = n; i > 1; i/=2)
            {
                a *=2;count++;
                a *=2;count++;
                a *=2;count++;
            }
            for (int i = n; i > 1; i/=2)
            {
                a *=2;count++;
            }
            return count;
        }
    
        static int LetraF(int n)
        {
            //2n + 2n2 + lg(n)
            int a =5;
            int count =0;
            for (int i = 0; i < n; i++)
            {
                a *= 3;
                a *= 3;
            }
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++)
                {
                    a *= 3;
                    a *= 3;
                }
            }

             for (int i = n; i > 1; i/=2)
            {
                a *=2;count++;
            }
            return count;
        }
    }
}