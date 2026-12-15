using System;

namespace prjEscola
{
	public class Pessoa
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
	        Console.WriteLine($"Nome: {Nome}");
	        Console.WriteLine($"CPF: {CPF}");
	        Console.WriteLine($"Idade: {Idade}");
	    }
	}
}
