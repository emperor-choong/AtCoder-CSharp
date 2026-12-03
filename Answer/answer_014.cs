string input1 = Console.ReadLine();
string[] array1 = input1.Split(' ');

int N = Convert.ToInt32(array1[0]);
int D = Convert.ToInt32(array1[1]);

string input2 = Console.ReadLine();
string[] array2 = input2.Split(' ');

int[] X = new int[N];
for (int i = 0; i < N; i++)
{
    X[i] = Convert.ToInt32(array2[i]);
}

List<int> P = new List<int>();
for (int i = 0; i < N; i++)
{
    bool isStandsApart = true;
    for (int j = 0; j < N; j++)
    {
        if(i != j) 
        {
            if (Math.Abs(X[i] - X[j]) < D)
            {
                isStandsApart = false;
                break;
            }
        }
    }

    if(isStandsApart == true)
    {
        P.Add(i+1);
    }
}

int K = P.Count;
Console.WriteLine(K);
for(int i = 0; i < K; i++)
{
    Console.Write(P[i] + " ");
}


