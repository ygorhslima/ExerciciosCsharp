using System;

namespace Ex03GerenciadorExpedicoesArqueologicas;

public class Program
{
    public static void Main(string[] args)
    {
        int opcao = 0;
        var artefatoService = new ArtefatoService();
        do
        {
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine("======= Gerenciador Arqueológico =======");
            Console.ResetColor();

            Console.WriteLine("""
            [1] Registrar Artefato
            [2] Listar Artefatos
            [3] Pesquisar Artefato por codigo
            [4] Pesquisar Artefato por categoria
            [5] Exibir Artefatos mais antigos
            [6] Ordenar por Importância História
            [7] Exibir Artefatos de um local
            [8] Sair
            """);
            Console.WriteLine("Escolha uma opção: ");
            opcao = int.Parse(Console.ReadLine() ?? "");

            switch (opcao)
            {
                case 1:
                    artefatoService.RegistrarArtefato();
                    break;
                case 2:
                    artefatoService.ListarArtefatos();
                    break;
                case 3:
                    artefatoService.PesquisarPorCodigo();
                    break;
                case 4:
                    artefatoService.PesquisarPorCategoria();
                    break;
                case 5:
                    artefatoService.ExibirArtefatosMaisAntigos();
                    break;
                case 6:
                    artefatoService.OrdenarPorImportanciaHistorica();
                    break;
                case 7:
                    artefatoService.ExibirArtefatosDeUmLocal();
                    break;
                case 8:
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Saindo do programa...");
                    Console.ResetColor();
                    break;
                default:
                    break;
            }
        }while(opcao != 8);
    }
}