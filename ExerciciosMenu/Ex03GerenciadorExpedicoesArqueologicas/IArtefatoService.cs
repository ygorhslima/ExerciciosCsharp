using System;

namespace Ex03GerenciadorExpedicoesArqueologicas;

public interface IArtefatoService
{
    public void RegistrarArtefato();
    public void ListarArtefatos();
    public void PesquisarPorCodigo();
    public void PesquisarPorCategoria();
    public void ExibirArtefatosMaisAntigos();
    public void OrdenarPorImportanciaHistorica();
    public void ExibirArtefatosDeUmLocal();
}
