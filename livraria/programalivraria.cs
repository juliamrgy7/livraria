using System;
using System.ComponentModel.Design.Serialization;
using Livraria; 

class Program
{
    static void Main()
    {
        Livro l1 = new Livro();
        l1.Titulo = "Senhor dos Anéis";
        l1.Autor = "J.R.R.Tolkien";
        l1.ano = 2020; 

       Livro l2 = new Livro();
        l2.Titulo = "Vestido de Noiva";
        l2.Autor = "Nelson Rodrigues";
        l2.ano = 1943;

        Console.WriteLine($"{l1.Titulo} - {l1.Autor} - ({l1.ano})");
        Console.WriteLine($"{l2.Titulo} - {l1.Autor} - ({l2.ano})");

        l1.Atualizacao(2025);
        l1.ExibirInformacoes();
        l2.ExibirInformacoes();

        Console.WriteLine($"Idade do livro '{l2.Titulo}' : {l2.CalcularIdade()} anos.");
    }
}
