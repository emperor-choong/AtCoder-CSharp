string input = Console.ReadLine();
string[] array = input.Split(' ');
int A = Convert.ToInt32(array[0]);
int B = Convert.ToInt32(array[1]);

if((A + B) == 9 || (A - B) == 9 || (A * B) == 9 || A == 9 * B)
{
    Console.WriteLine("Nine");
}
else
{
    Console.WriteLine("Nein");
}