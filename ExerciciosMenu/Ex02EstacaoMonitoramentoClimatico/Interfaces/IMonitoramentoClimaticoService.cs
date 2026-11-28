using System;

namespace Ex02EstacaoMonitoramentoClimatico.Interfaces;

public interface IMonitoramentoClimaticoService
{
    public void RegistrarSensor();
    public void ListarSensores();
    public void RegistrarNovaMedicao();
    public void PesquisarSensorPorCodigo();
    public void ExibirTemperaturasAcimaDe35();
    public void ExibirRegioesComBaixaUmidade();
    public void IdentificarMaiorTemperaturaRegistrada();
}
