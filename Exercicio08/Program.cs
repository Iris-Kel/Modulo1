namespace Exercicio08;

internal class Program
{
    static void Main(string[] args)
    {
        double notaDoAluno = 8.5;

        if (notaDoAluno >= 9.0)
        {
            Console.WriteLine($"Sua nota é {notaDoAluno}, você conseguiu alcançar um A! Parabéns");
        }
        else if (notaDoAluno >= 8.0 && notaDoAluno < 9.0)
        {
            Console.WriteLine($"Sua nota é {notaDoAluno}, você conseguiu alcançar um B! Muito bom");
        }
        else if (notaDoAluno >= 7.0 && notaDoAluno < 8.0)
        {
            Console.WriteLine($"Sua nota é {notaDoAluno}, você conseguiu alcançar um C! Mas pode melhorar!");
        }
        else if ( notaDoAluno >= 6.0 && notaDoAluno < 7.0)
        {
            Console.WriteLine($"Sua nota é {notaDoAluno}, você conseguiu alcançar um D! Estude mais para melhorar");
        }
        else
        {
            Console.WriteLine($"Sua nota é {notaDoAluno}, você conseguiu alcançar um F, infelizmente você foi reprovado");
        }
    }
}
