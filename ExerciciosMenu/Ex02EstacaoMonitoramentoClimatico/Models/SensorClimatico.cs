using System;

namespace Ex02EstacaoMonitoramentoClimatico.Models;

public class SensorClimatico
{
    public int CodigoSensor {get;set;}
    public string ?NomeRegiao {get;set;}
    public float TemperaturaAtual {get;set;}
    public float UmidadeAr {get;set;}
    public float VelocidadeVento {get;set;}
    public bool Status {get;set;}

    public void Info()
    {
        Console.WriteLine("-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=");
        Console.WriteLine($"""
        Codigo do sensor: {CodigoSensor}
        Nome da região: {NomeRegiao}
        Temperatura Atual: {TemperaturaAtual}°C
        Umidade do Ar: {UmidadeAr}%
        Velocidade do vento: {VelocidadeVento}km/h
        status: {(Status ? "Ativo" : "Inativo")}
        """);
        Console.WriteLine("-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=");
    }
}
