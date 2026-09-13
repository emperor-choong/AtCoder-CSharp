int N = Convert.ToInt32(Console.ReadLine());
string input = Console.ReadLine();
string[] array = input.Split(' ');

int[] A = new int[N];
for (int i = 0; i < N; i++)
{
    A[i] = Convert.ToInt32(array[i]);
}

List<int> B = A.ToList();

int j = 0;
while (j < B.Count-1) 
{
    bool isEaten = false;
    for (int k = j + 1; k < B.Count; k++)
    {
        if (B[j] == B[k])
        {
            B.RemoveAt(k);
            B.RemoveAt(j);
            isEaten = true;
            break;
        }
    }

    j++;

    if (isEaten == true)
    {
        j = 0;
    }
}

Console.WriteLine(B.Sum());