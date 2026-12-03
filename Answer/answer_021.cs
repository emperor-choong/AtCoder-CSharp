string input = Console.ReadLine();
string[] array = input.Split(' ');
int N = Convert.ToInt32(array[0]);
int M = Convert.ToInt32(array[1]);

string[] S = new string[N];
for(int i = 0; i < N; i++)
{
    S[i] = Console.ReadLine();
}

int count = 0;
bool found = false;
string clogged = "Faucet";
for (int i = 0; i < N; i++)
{
    for (int j = 0; j < M; j++)
    {
        if (S[i][j] == 'x')
        {
            if (j+1 < M && S[i][j+1] == 'x')
            {
                count = i + 1;
                found = true;
                break;
            }
            else if (i+1 < N && S[i+1][j] == 'x')
            {
                count = j + 1;
                found = true;
                clogged = "Drain";
                break;
            }
        }
    }

    if(found == true)
    {
        break;
    }
}

Console.WriteLine($"{clogged} {count}");










