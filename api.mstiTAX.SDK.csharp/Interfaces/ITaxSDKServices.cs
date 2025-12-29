using api.mstiTAX.SDK.csharp.Interfaces.Formulas;
using api.mstiTAX.SDK.csharp.Interfaces.NFe;

namespace api.mstiTAX.SDK.csharp.Interfaces
{
    public interface ITaxSDKServices
    {
        /// <summary>
        /// Serviço de configuração do ambiente
        /// </summary>
        IConfiguracoesAmbienteServices ServicoConfiguracoesAmbiente();


        /// <summary>
        /// Serviço de fórmulas de impostos
        /// </summary>
        IFormulasImpostosServices ServicoFormulasImpostos();

        /// <summary>
        /// Serviço de calculo de impostos da nota fiscal de serviço
        /// </summary>
        /// <returns></returns>
        INFSeImpostosServices ServicoNotaFiscalDeServicolImposto();

        /// <summary>
        /// Serviço de calculo de impostos da nota fiscal
        /// </summary>
        INFeImpostosServices ServicoNotaFiscalImposto();

        /// <summary>
        /// Serviço de regras fiscais da nota fiscal
        /// </summary>
        INFeRegrasFiscaisServices ServicoNotaFiscalRegra();

        /// <summary>
        /// Serviço de calculo de impostos da nota fiscal consumidor
        /// </summary>
        INFCeImpostosServices ServicoNotaFiscaConsumidorlImposto();

        /// <summary>
        /// Serviço de regras fiscais da nota fiscal consumidor
        /// </summary>
        INFCeRegrasFiscaisServices ServicoNotaFiscalConsumidorRegra();

        /// <summary>
        /// Serviço de teste de funcionamento da API
        /// </summary>
        IHealthCheckServices ServicoHealthCheck();

        /// <summary>
        /// Variáveis fiscais que podem ser utilizadas nas fórmulas ou expressões das regras tributárias
        /// </summary>
        IVariaveisFiscaisServices ServicoVariaveisFiscais();

        /// <summary>
        /// Servico relacionado ao gerenciamento dos registros do IBPT
        /// </summary>
        IIBPTServices ServicoIBPT();
    }
}