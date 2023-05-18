using api.mstiTAX.SDK.csharp.Interfaces;
using api.mstiTAX.SDK.csharp.Interfaces.Formulas;
using api.mstiTAX.SDK.csharp.Interfaces.NFe;
using api.mstiTAX.SDK.csharp.Services.Config;
using api.mstiTAX.SDK.csharp.Services.Formulas;
using api.mstiTAX.SDK.csharp.Services.HealthCheck;
using api.mstiTAX.SDK.csharp.Services.NFCe;
using api.mstiTAX.SDK.csharp.Services.NFe;
using api.mstiTAX.SDK.csharp.Services.VariaveisFiscais;
using api.mstiTAX.SDK.csharp.ViewModels.Config;

namespace api.mstiTAX.SDK.csharp.Services.SDKService
{
    public class TaxSDKServices : ITaxSDKServices
    {
        private readonly ConfigAmbienteSDK _configAmbienteSDK;
        private readonly IConfiguracoesAmbienteServices _configuracoesAmbienteServices;
        private readonly IFormulasImpostosServices _formulasImpostosServices;
        private readonly INFeImpostosServices _nfeImpostosServices;
        private readonly INFeRegrasFiscaisServices _nfeRegrasFiscaisServices;
        private readonly INFCeImpostosServices _nfceImpostosServices;
        private readonly INFCeRegrasFiscaisServices _nfceRegrasFiscaisServices;
        private readonly IHealthCheckServices _healthCheckServices;
        private readonly IVariaveisFiscaisServices _variaveisFiscaisServices;

        public TaxSDKServices(ConfigAmbienteSDK configAmbienteSDK)
        {
            this._configAmbienteSDK = configAmbienteSDK;
            _configuracoesAmbienteServices = new ConfiguracoesAmbienteServices(_configAmbienteSDK);
            _formulasImpostosServices      = new FormulasImpostosServices(_configAmbienteSDK);
            _nfeImpostosServices           = new NFeImpostosServices(_configAmbienteSDK);
            _nfeRegrasFiscaisServices      = new NFeRegrasFiscaisServices(_configAmbienteSDK);
            _nfceImpostosServices          = new NFCeImpostosServices(_configAmbienteSDK); 
            _nfceRegrasFiscaisServices     = new NFCeRegrasFiscaisServices(_configAmbienteSDK);
            _healthCheckServices           = new HealthCheckServices(_configAmbienteSDK);
            _variaveisFiscaisServices      = new VariaveisFiscaisServices(_configAmbienteSDK); 
        }

        /// <sumary>
        /// Serviço de configuração do ambiente
        /// </sumary>
        public IConfiguracoesAmbienteServices ServicoConfiguracoesAmbiente()
        {
            return _configuracoesAmbienteServices;
        }

        /// <sumary>
        /// Serviço de fórmulas de impostos
        /// </sumary>
        public IFormulasImpostosServices ServicoFormulasImpostos()
        {
            return _formulasImpostosServices;
        }

        /// <summary>
        /// Serviço de teste de funcionamento da API
        /// </summary>
        public IHealthCheckServices ServicoHealthCheck()
        {
            return _healthCheckServices;
        }

        /// <summary>
        /// Serviço de calculo de impostos da nota fiscal consumidor
        /// </summary>
        public INFCeImpostosServices ServicoNotaFiscaConsumidorlImposto()
        {
            return _nfceImpostosServices;
        }

        /// <summary>
        /// Serviço de regras fiscais da nota fiscal consumidor
        /// </summary>
        public INFCeRegrasFiscaisServices ServicoNotaFiscalConsumidorRegra()
        {
            return _nfceRegrasFiscaisServices;
        }

        /// <summary>
        /// Serviço de calculo de impostos da nota fiscal
        /// </summary>
        public INFeImpostosServices ServicoNotaFiscalImposto()
        {
            return _nfeImpostosServices;
        }

        /// <summary>
        /// Serviço de regras fiscais da nota fiscal
        /// </summary>
        public INFeRegrasFiscaisServices ServicoNotaFiscalRegra()
        {
            return _nfeRegrasFiscaisServices;
        }

        /// <summary>
        /// Variáveis fiscais que podem ser utilizadas nas fórmulas ou expressões das regras tributárias
        /// </summary>
        public IVariaveisFiscaisServices ServicoVariaveisFiscais()
        {
            return _variaveisFiscaisServices;
        }
    }
}