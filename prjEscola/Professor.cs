using System;

namespace prjEscola
{
	public class Professor : Pessoa
	{
	    public string Disciplina { get; private set; }
	    public double Salario { get; private set; }
	
	    public Professor(
	        string nome,
	        string cpf,
	        int idade,
	        string disciplina,
	        double salario) : base(nome, cpf, idade)
	    {
	    	
	        Disciplina = disciplina;
	        Salario = salario;
	    }
	
	    public override void Apresentar()
	    {
	        Console.WriteLine("\n--- DADOS DO PROFESSOR ---");
	        base.Apresentar();
	        Console.WriteLine("Disciplina: {0}", Disciplina);
	        Console.WriteLine("Salário: R$ {0:F2}", Salario);
	    }
	}
}
