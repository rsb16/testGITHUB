// See https://aka.ms/new-console-template for more information

Console.WriteLine("Hello, World!");

int Max(int[] tableau)
{
    return tableau.OrderBy(x => x).Last();
}


Console.WriteLine(Max(new int[] { 1, 5, 6, 3, 4, 2 }));