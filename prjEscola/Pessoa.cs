using System;

namespace prjEscola
{
	public abstract class Pessoa
	{
	    public string Nome { get; private set; }
	    public string CPF { get; private set; }
	    public int Idade { get; private set; }
	
	    public Pessoa(string nome, string cpf, int idade)
	    {
	        Nome = nome;
	        CPF = cpf;
	        Idade = idade;
	    }
	
	    public virtual void Apresentar()
	    {
	        Console.WriteLine("Nome: {0}", Nome);
	        Console.WriteLine("CPF: {0}", CPF);
	        Console.WriteLine("Idade: {0}", Idade);
	    }
	}
}
