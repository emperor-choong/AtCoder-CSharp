string S = Console.ReadLine();
int count = 0;
for (int i = 0; i < S.Length; i++)
{
    if (S[i] == 'o')
    {
        count++;
    }
}

if (count % 2 == 0)
{
    Console.WriteLine("even");

}
else
{
    Console.WriteLine("odd");
}