using System;

namespace Ex03GerenciadorExpedicoesArqueologicas;
public class ArtefatoModel
{
    public int Codigo {get;set;}
    public string ?Nome {get;set;}
    public string ?Local {get;set;}
    public int Ano {get;set;}
    public string ?Categoria {get;set;}
    public int NivelImportanciaHistorica {get;set;}
}
