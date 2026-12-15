using System;
using System.Collections.Generic;
using Ex02EstacaoMonitoramentoClimatico.Interfaces;
using Ex02EstacaoMonitoramentoClimatico.Models;

namespace Ex02EstacaoMonitoramentoClimatico.Services;

public class SensorClimaticoService : IMonitoramentoClimaticoService
{
    private const int limiteSensores = 15;
    readonly List<SensorClimatico> SensorClimativoList = new List<SensorClimatico>();

    public SensorClimatico? BuscarSensorPorCodigo(int codigo)
    {
        foreach (var sensor in SensorClimativoList)
        {
            if (sensor.CodigoSensor == codigo)
            {
                return sensor;
            }
        }
        return null;
    }


    public void RegistrarSensor()
    {
        if (SensorClimativoList.Count >= 15)
        {
            Console.WriteLine("ERRO! Limite de sensores atingidos!");
            return;
        }

        SensorClimatico sensor = new SensorClimatico();
        Console.Write("Codigo do Sensor: ");
        sensor.CodigoSensor = int.Parse(Console.ReadLine() ?? "");

        Console.Write("Nome de Região: ");
        sensor.NomeRegiao = Console.ReadLine();

        Console.Write("Temperatura Atual: ");
        sensor.TemperaturaAtual = float.Parse(Console.ReadLine() ?? "");

        Console.Write("Umidade do Ar: ");
        sensor.UmidadeAr = float.Parse(Console.ReadLine() ?? "");

        Console.Write("Velocidade do Vento: ");
        sensor.VelocidadeVento = float.Parse(Console.ReadLine() ?? "");

        sensor.Status = true;

        SensorClimativoList.Add(sensor);
    }

    public void ListarSensores()
    {
        foreach (var item in SensorClimativoList)
        {
            item.Info();
        }
    }

    public void PesquisarSensorPorCodigo()
    {
        Console.Write("Codigo: ");
        int codigo = int.Parse(Console.ReadLine() ?? "");
        var buscarSensor = BuscarSensorPorCodigo(codigo);
        buscarSensor?.Info();
    }

    public void RegistrarNovaMedicao()
    {
        Console.Write("Codigo do sensor: ");
        int codigo = int.Parse(Console.ReadLine() ?? "");
        SensorClimatico? sensor = BuscarSensorPorCodigo(codigo);

        Console.Write("Codigo do Sensor: ");
        sensor?.CodigoSensor = int.Parse(Console.ReadLine() ?? "");

        Console.Write("Nome de Região: ");
        sensor?.NomeRegiao = Console.ReadLine();

        Console.Write("Temperatura Atual: ");
        sensor?.TemperaturaAtual = float.Parse(Console.ReadLine() ?? "");

        Console.Write("Umidade do Ar: ");
        sensor?.UmidadeAr = float.Parse(Console.ReadLine() ?? "");

        Console.Write("Velocidade do Vento: ");
        sensor?.VelocidadeVento = float.Parse(Console.ReadLine() ?? "");

        sensor?.Status = true;
    }


    public void ExibirRegioesComBaixaUmidade()
    {
        int contador = 0;
        foreach (var sensor in SensorClimativoList)
        {
            if (sensor.UmidadeAr < 30)
            {
                Console.WriteLine($"{sensor.NomeRegiao} - {sensor.UmidadeAr}%");
                contador++;
            }
        }
        if (contador == 0)
        {
            Console.WriteLine("nenhuma região com umidade abaixo de 30%");
        }
    }

    public void ExibirTemperaturasAcimaDe35()
    {
        int contador = 0;
        foreach (var sensor in SensorClimativoList)
        {
            if (sensor.TemperaturaAtual > 35)
            {
                Console.WriteLine($"Região: {sensor.NomeRegiao} | Temperatura: {sensor.TemperaturaAtual}°C");
                contador++;
            }
        }
        if(contador == 0)
        {
            Console.WriteLine("Nenhuma região com temperatura acima de 35°C");
        }
    }

    public void IdentificarMaiorTemperaturaRegistrada()
    {
        if(SensorClimativoList.Count == 0)
        {
            Console.WriteLine("Nenhum Sensor cadastrado");
            return;
        }
        var maiorSensor = SensorClimativoList[0];
        foreach (var sensor in SensorClimativoList)
        {
            if(sensor.TemperaturaAtual > maiorSensor.TemperaturaAtual)
            {
                maiorSensor = sensor;
            }
        }
        Console.WriteLine("Sensor com a maior temperatura registrada");
        maiorSensor.Info();
    }
}
