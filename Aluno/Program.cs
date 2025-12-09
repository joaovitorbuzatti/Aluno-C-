using System.Globalization;

namespace Alunos;
public class Program
{
    public static void Main(string[] args)
    {
        Aluno aluno = new Aluno();
        Console.WriteLine("digite o nome do aluno: ");
        aluno.nome = Console.ReadLine();
        Console.WriteLine("digite as notas do aluno: ");
        aluno.nota1 = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);
        aluno.nota2 = double.Parse(Console.ReadLine(),  CultureInfo.InvariantCulture);
        aluno.nota3 = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);

        Console.WriteLine("nota final: " + aluno.TotalNota().ToString("F2", CultureInfo.InvariantCulture));

        if (aluno.Aprovado())
        {
            Console.WriteLine("Aprovado");
        }
        else
        {
            Console.WriteLine("Reprovado");
            Console.WriteLine("pontos faltantes: " + aluno.PontosFaltantes().ToString("F2", CultureInfo.InvariantCulture));
        }
        
    }
}

