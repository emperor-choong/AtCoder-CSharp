string input1 = Console.ReadLine();
string[] array1 = input1.Split(' ');

int N = Convert.ToInt32(array1[0]);
int V = Convert.ToInt32(array1[1]);

string input2 = Console.ReadLine();
string[] array2 = input2.Split(' ');

int[] W = new int[N];
for (int i = 0; i < N; i++)
{
    W[i] = Convert.ToInt32(array2[i]);
}

int total_happiness = 0;
for(int i = 1; i <= N; i++)
{
    for (int j = i + 1; j <= N; j++)
    {
        for (int k = j + 1; k <= N; k++)
        {
            if (i + j + k <= V)
            {
                int sum = W[i-1] + W[j-1] + W[k-1];
                if (sum > total_happiness)
                {
                    total_happiness = sum;
                }
            } 
        }
    }
}

Console.WriteLine(total_happiness);