int N = Convert.ToInt32(Console.ReadLine());
string S = Console.ReadLine();

for(int i = 0; i < N; i++)
{
    if (S[i] == 'A')
    {
        Console.Write("Alpha");
    }
    else if (S[i] == 'B')
    {
        Console.Write("Bravo");
    }
    else if (S[i] == 'C')
    {
        Console.Write("Charlie");
    }

    Console.Write(" ");
}