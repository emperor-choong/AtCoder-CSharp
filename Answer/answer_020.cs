string input = Console.ReadLine();
string[] array = input.Split(' ');
int A = Convert.ToInt32(array[0]);
int B = Convert.ToInt32(array[1]);

if(A > 0 && B > 0)
{
    Console.WriteLine("Yes");
}
else if (A < 0 && B < 0)
{
    Console.WriteLine("Yes");
}
else
{
    Console.WriteLine("No");
}










