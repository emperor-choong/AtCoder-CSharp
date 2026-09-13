int N = Convert.ToInt32(Console.ReadLine());
string input = Console.ReadLine();
string[] array = input.Split(' ');

int[] A = new int[N];
for (int i = 0; i < N; i++)
{
    A[i] = Convert.ToInt32(array[i]);
}

int yen1 = 0;
int yen10 = 0;
int yen100 = 0;
for (int i = 0; i < N; i++)
{
    int pay = (int)Math.Ceiling(A[i] / 1000.0) * 1000;
    int balance = pay - A[i];
    yen100 = yen100 + balance / 100;
    balance = balance % 100;
    yen10 = yen10 + balance / 10;
    balance = balance % 10;
    yen1 = yen1 + balance / 1;
}

Console.WriteLine($"{yen1} {yen10} {yen100}");