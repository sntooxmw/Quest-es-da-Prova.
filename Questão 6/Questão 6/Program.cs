int num1, num2, num3;
int pes1, pes2, pes3;
int numtotal;
int pestotal;
int medtotal;
Console.WriteLine("Digite a primeira nota");
num1 = int.Parse(Console.ReadLine());
Console.WriteLine("Digite a segunda nota");
num2 = int.Parse(Console.ReadLine());
Console.WriteLine("Digite a terceira nota");
num3 = int.Parse(Console.ReadLine());

Console.WriteLine("Digite o primeiro peso");
pes1 = int.Parse(Console.ReadLine());
Console.WriteLine("Digite o segundo peso");
pes2 = int.Parse(Console.ReadLine());
Console.WriteLine("Digite o terceiro peso");
pes3 = int.Parse(Console.ReadLine());

numtotal = ((num1 * pes1) + (num2 * pes2) + (num3 * pes3));
pestotal = (pes1 + pes2 + pes3);
medtotal = (numtotal / pestotal);

Console.WriteLine($"A média ponderda deese aluno será: {medtotal}");
if (medtotal>= 7)
{
    Console.WriteLine("Oaluno está Aprovado!");
}
else
{
    Console.WriteLine("O aluno está de Recuperação!");
}
if (medtotal < 5)
{
    Console.WriteLine("O aluno está Reprovado!");
}