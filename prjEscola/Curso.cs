using System;
using System.Collections.Generic;

namespace prjEscola
{
	public class Curso
	{
	    public string Nome {get; private set;}
	    public int CargaHoraria {get; private set;}
	    public string Modalidade {get; private set;}

	    public List<string> Disciplinas {get; private set;}
	    
	    public Curso(
        	string nome,
        	int cargaHoraria,
        	string modalidade
    	)
		{
	        Nome = nome;
	        CargaHoraria = cargaHoraria;
	        Modalidade = modalidade;
	        
	        Disciplinas = new List<string>();
	        
		}
	    
	    public void AdicionarDisciplina(string disciplina)
	    {
	    	Disciplinas.Add(disciplina);
	    }

	    public void ExibirCurso()
	    {
	        Console.WriteLine("\n--- DADOS DO CURSO ---");
	        Console.WriteLine("Nome: {0}", Nome);
	        Console.WriteLine("Carga horária: {0} horas", CargaHoraria);
	        Console.WriteLine("Modalidade: {0}", Modalidade);
	        Console.WriteLine("--- DISCIPLINAS ---");
	        foreach(string disciplina in Disciplinas){
	        	Console.WriteLine("- {0}", disciplina);
	        }
	    }
	}
}
