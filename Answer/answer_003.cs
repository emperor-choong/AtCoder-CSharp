string input = Console.ReadLine();
string[] array = input.Split(' ');
int N = Convert.ToInt32(array[0]);
int K = Convert.ToInt32(array[1]);

Console.WriteLine(N-K+1);