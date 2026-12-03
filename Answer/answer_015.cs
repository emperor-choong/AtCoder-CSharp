string input = Console.ReadLine();
string[] array = input.Split(' ');

int N = Convert.ToInt32(array[0]);
int M = Convert.ToInt32(array[1]);

int[] x = new int[N];
int j = 0;
for (int i = 0; i < M; i++)
{
    x[j] = x[j] + 1;
    j++;

    if(j == N)
    {
        j = 0;
    }
}

for(int i = 0; i < N; i++)
{
    Console.WriteLine(x[i]);
}