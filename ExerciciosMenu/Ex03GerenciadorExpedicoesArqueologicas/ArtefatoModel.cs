using System;
using System.Linq;

namespace Ex03GerenciadorExpedicoesArqueologicas;
public class ArtefatoModel
{
    public int Codigo {get;set;}
    public string ?Nome {get;set;}
    public string ?Local {get;set;}
    public int Ano {get;set;}
    public string ?Categoria {get;set;}
    public int NivelImportanciaHistorica {get;set;}

    public void Info()
    {
        Console.WriteLine();
        Console.ForegroundColor = ConsoleColor.Cyan;
        
        Utils.Linha("-=",15);
        Console.WriteLine($"""
        Codigo: {Codigo}
        Nome: {Nome}
        Local: {Local}
        Ano: {Ano}
        Categoria: {Categoria}
        Nível de Importância Histórica: {NivelImportanciaHistorica}
        """);
        Utils.Linha("-=",15);

        Console.ResetColor();
        Console.WriteLine();
    }
}
