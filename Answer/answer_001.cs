string input = Console.ReadLine();
string[] array = input.Split(' ');
int H = Convert.ToInt32(array[0]);
int W = Convert.ToInt32(array[1]);

string result = W * 10000 >= 25 * H * H ? "Yes" : "No";
Console.WriteLine(result);