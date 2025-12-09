namespace Alunos;

public class Aluno
{
    public string nome;
    public double nota1;
    public double nota2;
    public double nota3;

    public double TotalNota()
    {
        return nota1 + nota2 + nota3;
    }

    public bool Aprovado()
    {
        if (TotalNota() >= 60.0)
        {
            return true;
        }
        else
        {
            return false;
        }
    }

    public double PontosFaltantes()
    {
        if (Aprovado())
        {
            return 0.0;
        }
        else
        {
            return 60.0 - TotalNota();
        }
    }
    
}