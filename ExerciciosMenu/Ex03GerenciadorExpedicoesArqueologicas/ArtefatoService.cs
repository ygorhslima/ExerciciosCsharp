using System;
using System.Collections.Generic;

namespace Ex03GerenciadorExpedicoesArqueologicas;

public class ArtefatoService : IArtefatoService
{
    private readonly List<ArtefatoModel> artefatosList = new List<ArtefatoModel>();

    public void RegistrarArtefato()
    {
        // criando um novo artefato
        ArtefatoModel artefato = new ArtefatoModel();

        Console.Write("Código: ");
        artefato.Codigo = int.Parse(Console.ReadLine() ?? "");

        Console.Write("Nome: ");
        artefato.Nome = Console.ReadLine() ?? "";

        Console.Write("local: ");
        artefato.Local = Console.ReadLine() ?? "";

        Console.Write("Ano: ");
        artefato.Ano = int.Parse(Console.ReadLine() ?? "");

        Console.Write("Categoria: ");
        artefato.Categoria = Console.ReadLine() ?? "";

        Console.Write("Nivel de Importância (1 a 5): ");
        artefato.NivelImportanciaHistorica = int.Parse(Console.ReadLine() ?? "");

        artefatosList.Add(artefato);
        Utils.MensagemSucesso("Artefato adicionado com sucesso na lista.");
    }

    public void ListarArtefatos()
    {
        if(artefatosList.Count == 0)
        {
            Utils.MensagemAlerta("Alerta! A lista de Artefatos está vazia. Não é possível listar artefatos");
            return;
        }
        foreach (var artefato in artefatosList)
        {
            artefato.Info();
        }
    }

    public void PesquisarPorCodigo()
    {
        throw new NotImplementedException();
    }

    public void PesquisarPorCategoria()
    {
        throw new NotImplementedException();
    }

    public void ExibirArtefatosMaisAntigos()
    {
        throw new NotImplementedException();
    }

    public void ExibirArtefatosDeUmLocal()
    {
        throw new NotImplementedException();
    }

    public void OrdenarPorImportanciaHistorica()
    {
        throw new NotImplementedException();
    }
}
