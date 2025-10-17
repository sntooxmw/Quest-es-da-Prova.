Console.WriteLine("Digite o número inicial");
int inicial = int.Parse(Console.ReadLine());

Console.WriteLine("Digite o número final");
int final = int.Parse(Console.ReadLine());

for (int xexe = inicial; xexe <= final; xexe++)
{
    Console.WriteLine($"\nTabuada de {xexe}");

    for (int j = 1; j <= 10; j++)
    {
        Console.WriteLine($"{xexe} * {j} = {xexe * j}");
    }
}