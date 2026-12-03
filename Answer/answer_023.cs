
string[] input1 = Console.ReadLine().Split(' ');
int N = Convert.ToInt32(input1[0]);
int M = Convert.ToInt32(input1[1]);

string[] input2 = Console.ReadLine().Split(' ');
int[] A = new int[N];

for(int i = 0; i < N; i++)
{
    A[i] = Convert.ToInt32(input2[i]);
}

int[] X = new int[M];
int[] Y = new int[M];

for(int i = 0; i < M; i++)
{
    string[] input3 = Console.ReadLine().Split(' ');
    X[i] = Convert.ToInt32(input3[0]);
    Y[i] = Convert.ToInt32(input3[1]);
}

for(int i = 0; i < M; i++)
{
    for(int j = 0; j < N; j++)
    {
        if (X[i] == A[j])
        {
            A[j] = Y[i];
            break;
        }
    }
}

Array.Sort(A);

foreach(int number in A)
{
    Console.Write(number + " ");
}
















