string input1 = Console.ReadLine();
string input2 = Console.ReadLine();

char[,] S = new char[2, 2];
S[0, 0] = input1[0];
S[0, 1] = input1[1];
S[1, 0] = input2[0];
S[1, 1] = input2[1];

if (S[0, 0] == 'A')
{
    if (S[0, 1] == 'D' || S[1, 0] == 'D')
    {
        Console.WriteLine("Yes");
    }
    else
    {
        Console.WriteLine("No");
    }
}
else if (S[0, 1] == 'A')
{
    if (S[0, 0] == 'D' || S[1, 1] == 'D')
    {
        Console.WriteLine("Yes");
    }
    else
    {
        Console.WriteLine("No");
    }
}
else if (S[1, 0] == 'A')
{
    if (S[0, 0] == 'D' || S[1, 1] == 'D')
    {
        Console.WriteLine("Yes");
    }
    else
    {
        Console.WriteLine("No");
    }

}
else if (S[1, 1] == 'A')
{
    if (S[0, 1] == 'D' || S[1, 0] == 'D')
    {
        Console.WriteLine("Yes");
    }
    else
    {
        Console.WriteLine("No");
    }
}






