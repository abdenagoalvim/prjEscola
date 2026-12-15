using System;
using System.Collections.Generic;

namespace prjEscola
{
	public class Turma
	{
	    public string Codigo { get; private set; }
	    public string Turno { get; private set; }
	
	    public Curso Curso { get; private set; }
	    public Professor Professor { get; private set; }
	
	    public List<Aluno> Alunos { get; private set; }

	    public Turma(
	        string codigo,
	        string turno,
	        Curso curso,
	        Professor professor
	    )
		{
	        Codigo = codigo;
	        Turno = turno;
	        Curso = curso;
	        Professor = professor;
	
	        Alunos = new List<Aluno>();
		}
	    
	    public void AdicionarAluno(Aluno aluno)
	    {
	        Alunos.Add(aluno);
	    }

	    public void ExibirTurma()
	    {
	        Console.WriteLine("\n--- DADOS DA TURMA ---");
	        Console.WriteLine("Código: {0}", Codigo);
	        Console.WriteLine("Turno: {0}", Turno);
	        Console.WriteLine("Curso: {0}", Curso.Nome);
	        Console.WriteLine("Professor: {0}", Professor.Nome);
	        Console.WriteLine("--- ALUNOS ---");
	
	        foreach (Aluno aluno in Alunos)
	        {
	            Console.WriteLine("{0} - {1}", aluno.Matricula, aluno.Nome);
	        }
	    }
	}
}
