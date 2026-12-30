Console.WriteLine("Digite a palavra a ser invertida: ");
string s = Console.ReadLine();

Stack<string> stringEmPilha = new Stack<string>();

for (int i = 0; i < s.Length; i++)
{
    stringEmPilha.Push(s[i].ToString());
}

foreach (string letra in stringEmPilha)
{
    Console.Write(letra);
}


