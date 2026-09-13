int N = Convert.ToInt32(Console.ReadLine());

for(int i = 1; i <= N; i++)
{
    if (i % 3 == 0)
    {
        Console.WriteLine("Fizz");
    }
    else
    {
        Console.WriteLine(i);
    }           
}