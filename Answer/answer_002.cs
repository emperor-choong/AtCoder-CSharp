int N = Convert.ToInt32(Console.ReadLine());
string input = Console.ReadLine();
string[] array = input.Split(' ');

int[] A = new int[N];
for (int i = 0; i < N; i++)
{
    A[i] = Convert.ToInt32(array[i]);
}

int count = 0;
for (int i = 1; i <= N-2; i++)
{
    if(A[i] > A[i-1] && A[i] > A[i+1])
    {
        count++;
    }
}

Console.WriteLine(count);