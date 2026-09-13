string S = Console.ReadLine();
string sum = "";
for (int i = 0; i < S.Length; i++)
{
    if (i == S.Length-1)
    {
        sum = sum + S[i];
    }
    else
    {
        sum = sum + S[i] + "o";
    }   
}

Console.WriteLine(sum);