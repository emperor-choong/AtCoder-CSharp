int N = Convert.ToInt32(Console.ReadLine());

string[] S = new string[N];
for(int i = 0; i < N; i++)
{
    S[i] = Console.ReadLine();
}

string[] sLower = new string[N];
for(int i = 0; i < N; i++)
{
    sLower[i] = S[i].ToLower();
}

List<string> answer = new List<string>();
for(int i = 0; i < N; i++)
{
    if (!answer.Contains(sLower[i]))
    {
        answer.Add(sLower[i]);
    }
}

int max = 0;
for(int i = 0; i < answer.Count; i++)
{
    int count = 0;
    for(int j = 0; j < N; j++)
    {
        if (sLower[j] == answer[i])
        {
            count++;
        }
    }

    if(count > max)
    {
        max = count;
    }
}

Console.WriteLine(max);