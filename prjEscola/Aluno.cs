using System;

namespace prjEscola
{
	public class Aluno : Pessoa
	{
	    public string Matricula { get; private set; }
	    public string Turma { get; private set; }
	
	    public Aluno(
	        string nome,
	        string cpf,
	        int idade,
	        string matricula,
	        string turma
	    ) : base(nome, cpf, idade)
	    {
	        Matricula = matricula;
	        Turma = turma;
	    }
	
	    public override void Apresentar()
	    {
	        Console.WriteLine("\n--- DADOS DO ALUNO ---");
	        base.Apresentar();
	        Console.WriteLine("Matrícula: {0}", Matricula);
	        Console.WriteLine("Turma: {0}", Turma);
	    }
	}
}
