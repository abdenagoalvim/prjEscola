using System;

namespace prjEscola
{
	public class Funcionario : Pessoa
	{
	    public string Cargo { get; private set; }
	    public double Salario { get; private set; }
	
	    public Funcionario(
	        string nome,
	        string cpf,
	        int idade,
	        string cargo,
	        double salario
	    ) : base(nome, cpf, idade)
	    {
	        Cargo = cargo;
	        Salario = salario;
	    }
	    public override void Apresentar()
	    {
	        Console.WriteLine("\n--- DADOS DO FUNCIONÁRIO ---");
	        base.Apresentar();
	        Console.WriteLine("Cargo: {0}", Cargo);
	        Console.WriteLine("Salário: R$ {0:F2}", Salario);
	    }
	}
}
