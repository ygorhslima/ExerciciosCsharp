using System;
using Spectre.Console;
using Ex02EstacaoMonitoramentoClimatico.Services;

public class Program
{
    public static void Main(string[] args)
    {
        var sensorClimaticoService = new SensorClimaticoService();
        string opcao = "";

        do
        {
            Console.Clear();
            
            // Cria um cabeçalho visual bonito
            AnsiConsole.Write(
                new FigletText("Clima Monitor")
                    .LeftJustified()
                    .Color(Color.Cyan1));

            // Cria o menu interativo navegável pelas setas
            opcao = AnsiConsole.Prompt(
                new SelectionPrompt<string>()
                    .Title("[bold yellow]Escolha uma operação usando as setas e Enter:[/]")
                    .PageSize(10)
                    .HighlightStyle(new Style(Color.Black, Color.Cyan1))
                    .AddChoices(new[] {
                        "1. Registrar sensor",
                        "2. Listar sensores",
                        "3. Registrar nova medição",
                        "4. Pesquisar sensor por código",
                        "5. Exibir temperaturas acima de 35°C",
                        "6. Exibir regiões com baixa umidade",
                        "7. Identificar maior temperatura registrada",
                        "8. Sair"
                    }));

            AnsiConsole.WriteLine(); // Espaço visual

            switch (opcao)
            {
                case "1. Registrar sensor":
                    sensorClimaticoService.RegistrarSensor();
                    break;
                case "2. Listar sensores":
                    sensorClimaticoService.ListarSensores();
                    break;
                case "3. Registrar nova medição":
                    sensorClimaticoService.RegistrarNovaMedicao();
                    break;
                case "4. Pesquisar sensor por código":
                    sensorClimaticoService.PesquisarSensorPorCodigo();
                    break;
                case "5. Exibir temperaturas acima de 35°C":
                    sensorClimaticoService.ExibirTemperaturasAcimaDe35();
                    break;
                case "6. Exibir regiões com baixa umidade":
                    sensorClimaticoService.ExibirRegioesComBaixaUmidade();
                    break;
                case "7. Identificar maior temperatura registrada":
                    sensorClimaticoService.IdentificarMaiorTemperaturaRegistrada();
                    break;
                case "8. Sair":
                    AnsiConsole.MarkupLine("[bold green]Saindo do programa...[/]");
                    break;
            }

            // Pausa para o usuário ler o resultado antes do Console.Clear() limpar a tela
            if (opcao != "8. Sair")
            {
                AnsiConsole.MarkupLine("\n[grey]Pressione qualquer tecla para voltar ao menu...[/]");
                Console.ReadKey(true);
            }

        } while (opcao != "8. Sair");
    }
}
