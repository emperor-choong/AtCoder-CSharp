int N = Convert.ToInt32(Console.ReadLine());
string input = Console.ReadLine();
string[] array = input.Split(' ');

int[] A = new int[N];
for (int i = 0; i < N; i++)
{
    A[i] = Convert.ToInt32(array[i]);
}

int sum = 0;
int half = N / 2;
for(int i = 0; i < N; i++)
{
    if(i >= half)
    {
        sum = sum + A[i];
    }
}

Console.WriteLine(sum);