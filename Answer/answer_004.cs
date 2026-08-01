int N = Convert.ToInt32(Console.ReadLine());
string S = Console.ReadLine();

int count = 0;
for(int i = 0; i < N; i++)
{
    if (S[i] == 'x')
    {
        if (i == 0)
        {
            if(N == 1)
            {
                count++;
            }
            else
            {
                if (S[i + 1] == 'x')
                {
                    count++;
                }
            }
        }
        else if (i == N - 1)
        {
            if (S[i - 1] == 'x')
            {
                count++;
            }
        }
        else
        {
            if (S[i - 1] == 'x' && S[i + 1] == 'x')
            {
                count++;
            }
        }
    }    
}

Console.WriteLine(count);