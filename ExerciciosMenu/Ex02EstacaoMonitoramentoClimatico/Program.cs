using System;
using System.Threading;
using Ex02EstacaoMonitoramentoClimatico.Services;

public class Program
{
    public static void Main(string[] args)
    {
        int opcao = 0;
        var sensorClimaticoService = new SensorClimaticoService();
        do
        {
            Console.WriteLine("""
            ======= MONITORAMENTO CLIMÁTICO =======

            [1] Registrar sensor
            [2] Listar sensores
            [3] Registrar nova medição
            [4] Pesquisar sensor por código
            [5] Exibir temperaturas acima de 35°C
            [6] Exibir regiões com baixa umidade
            [7] Identificar maior temperatura registrada
            [8] Sair
            """);
            Console.WriteLine("Escolha uma opção: ");
            opcao = int.Parse(Console.ReadLine() ?? "");

            switch (opcao)
            {
                case 1:
                    sensorClimaticoService.RegistrarSensor();
                    break;
                case 2:
                    sensorClimaticoService.ListarSensores();
                    break;
                case 3:
                    sensorClimaticoService.RegistrarNovaMedicao();
                    break;
                case 4:
                    sensorClimaticoService.PesquisarSensorPorCodigo();
                    break;
                case 5:
                    sensorClimaticoService.ExibirTemperaturasAcimaDe35();
                    break;
                case 6:
                    sensorClimaticoService.ExibirRegioesComBaixaUmidade();
                    break;
                case 7:
                    sensorClimaticoService.IdentificarMaiorTemperaturaRegistrada();
                    break;
                case 8:
                    Console.WriteLine("Saindo do programa");
                    break;
                default:
                    break;
            }
        } while (opcao != 8);
    }
}