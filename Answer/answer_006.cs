int N = Convert.ToInt32(Console.ReadLine());
string input = Console.ReadLine();
string[] array = input.Split(' ');

int[] C = new int[N];
for (int i = 0; i < N; i++)
{
    C[i] = Convert.ToInt32(array[i]);
}

Dictionary<int, int> count = new Dictionary<int, int>();

foreach (int number in C)
{
    if (count.ContainsKey(number))
    {
        count[number]++;
    }
    else
    {
        count[number] = 1;
    }
}

int mostFrequent = count.OrderByDescending(x => x.Value).First().Key;

int result = 0;
for(int i = 0; i < C.Length; i++)
{
    if (C[i] != mostFrequent)
    {
        result++;
    }
}

Console.WriteLine(result);