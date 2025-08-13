namespace Exercicio07;

internal class Program
{
    static void Main(string[] args)
    {
        string senhaCorreta = "aulaCsharp";
        string senhaDigitada = "aulaCsharp";


       if (senhaCorreta == senhaDigitada)
        {
            Console.WriteLine($"Senha digitada: {senhaDigitada}");
            Console.WriteLine("Senha correta, acesso liberado");
        }
       else
        {
            Console.WriteLine($"Senha digitada: {senhaDigitada}");
            Console.WriteLine("Senha incorreta, tente novamente");
        }
    }
}
