using api.mstiTAX.SDK.csharp.Interfaces;
using api.mstiTAX.SDK.csharp.Interfaces.Formulas;
using api.mstiTAX.SDK.csharp.Interfaces.NFe;
using api.mstiTAX.SDK.csharp.Services.Config;
using api.mstiTAX.SDK.csharp.Services.ExportarImportarFormulasERegras;
using api.mstiTAX.SDK.csharp.Services.Formulas;
using api.mstiTAX.SDK.csharp.Services.HealthCheck;
using api.mstiTAX.SDK.csharp.Services.IBPT;
using api.mstiTAX.SDK.csharp.Services.NFCe;
using api.mstiTAX.SDK.csharp.Services.NFe;
using api.mstiTAX.SDK.csharp.Services.NFSe;
using api.mstiTAX.SDK.csharp.Services.VariaveisFiscais;
using api.mstiTAX.SDK.csharp.ViewModels.Config;
using System;

namespace api.mstiTAX.SDK.csharp.Services.SDKService
{
    public class TaxSDKServices : ITaxSDKServices
    {
        private readonly ConfigAmbienteSDK _configAmbienteSDK;
        private readonly IConfiguracoesAmbienteServices _configuracoesAmbienteServices;
        
        private readonly IFormulasImpostosServices _formulasImpostosServices;
        
        private readonly INFSeImpostosServices _nfseImpostosServices;
        private readonly INFSeRegrasFiscaisServices _nfseRegrasFiscaisServices;

        private readonly INFeImpostosServices _nfeImpostosServices;
        private readonly INFeRegrasFiscaisServices _nfeRegrasFiscaisServices;
        
        private readonly INFCeImpostosServices _nfceImpostosServices;
        private readonly INFCeRegrasFiscaisServices _nfceRegrasFiscaisServices;
        
        private readonly IHealthCheckServices _healthCheckServices;
        private readonly IVariaveisFiscaisServices _variaveisFiscaisServices;
        private readonly IIBPTServices _iIBPTServices;
        private readonly IExportarImportarServicos _exportarImportarServicos;

        public TaxSDKServices(ConfigAmbienteSDK configAmbienteSDK)
        {
            this._configAmbienteSDK = configAmbienteSDK;
            _configuracoesAmbienteServices = new ConfiguracoesAmbienteServices(_configAmbienteSDK);
            _formulasImpostosServices = new FormulasImpostosServices(_configAmbienteSDK);
            _nfeImpostosServices = new NFeImpostosServices(_configAmbienteSDK);
            _nfeRegrasFiscaisServices = new NFeRegrasFiscaisServices(_configAmbienteSDK);
            _nfceImpostosServices = new NFCeImpostosServices(_configAmbienteSDK);
            _nfceRegrasFiscaisServices = new NFCeRegrasFiscaisServices(_configAmbienteSDK);
            _healthCheckServices = new HealthCheckServices(_configAmbienteSDK);
            _variaveisFiscaisServices = new VariaveisFiscaisServices(_configAmbienteSDK);
            _iIBPTServices = new IBPTServices(_configAmbienteSDK);
            _exportarImportarServicos = new ExportarImportarServicos(_configAmbienteSDK);
            _nfseImpostosServices = new NFSeImpostosServices(_configAmbienteSDK);
            _nfseRegrasFiscaisServices = new NFSeRegrasFiscaisServices(_configAmbienteSDK);
        }

        /// <summary>
        /// Serviço de gerenciamento da tabela IBPT
        /// </summary>
        public IIBPTServices ServicoIBPT()
        {
            this.VerificaConfiguracaoSDK();
            return _iIBPTServices;
        }

        /// <summary>
        /// Serviço de configuração do ambiente
        /// </summary>
        public IConfiguracoesAmbienteServices ServicoConfiguracoesAmbiente()
        {
            this.VerificaConfiguracaoSDK();
            return _configuracoesAmbienteServices;
        }

        /// <summary>
        /// Serviço de fórmulas de impostos
        /// </summary>
        public IFormulasImpostosServices ServicoFormulasImpostos()
        {
            this.VerificaConfiguracaoSDK();
            return _formulasImpostosServices;
        }

        /// <summary>
        /// Serviço de teste de funcionamento da API
        /// </summary>
        public IHealthCheckServices ServicoHealthCheck()
        {
            this.VerificaConfiguracaoSDK();
            return _healthCheckServices;
        }

        /// <summary>
        /// Serviço de calculo de impostos da nota fiscal consumidor
        /// </summary>
        public INFSeImpostosServices ServicoNotaFiscalDeServicolImposto()
        {
            this.VerificaConfiguracaoSDK();
            return _nfseImpostosServices;
        }

        /// <summary>
        /// Serviço de regras fiscais da nota fiscal de serviço
        /// </summary>
        public INFSeRegrasFiscaisServices ServicoNotaFiscalDeServicos()
        {
            this.VerificaConfiguracaoSDK();
            return _nfseRegrasFiscaisServices;
        }

        /// <summary>
        /// Serviço de calculo de impostos da nota fiscal consumidor
        /// </summary>
        public INFCeImpostosServices ServicoNotaFiscaConsumidorlImposto()
        {
            this.VerificaConfiguracaoSDK();
            return _nfceImpostosServices;
        }

        /// <summary>
        /// Serviço de regras fiscais da nota fiscal consumidor
        /// </summary>
        public INFCeRegrasFiscaisServices ServicoNotaFiscalConsumidorRegra()
        {
            this.VerificaConfiguracaoSDK();
            return _nfceRegrasFiscaisServices;
        }

        /// <summary>
        /// Serviço de calculo de impostos da nota fiscal
        /// </summary>
        public INFeImpostosServices ServicoNotaFiscalImposto()
        {
            this.VerificaConfiguracaoSDK();
            return _nfeImpostosServices;
        }

        /// <summary>
        /// Serviço de regras fiscais da nota fiscal
        /// </summary>
        public INFeRegrasFiscaisServices ServicoNotaFiscalRegra()
        {
            this.VerificaConfiguracaoSDK();
            return _nfeRegrasFiscaisServices;
        }

        /// <summary>
        /// Variáveis fiscais que podem ser utilizadas nas fórmulas ou expressões das regras tributárias
        /// </summary>
        public IVariaveisFiscaisServices ServicoVariaveisFiscais()
        {
            this.VerificaConfiguracaoSDK();
            return _variaveisFiscaisServices;
        }

        /// <summary>
        /// Serviço para exportar e importar regras e fórmulas.
        /// </summary>
        public IExportarImportarServicos ServicoExportarImportar()
        {
            this.VerificaConfiguracaoSDK();
            return _exportarImportarServicos;
        }

        private void VerificaConfiguracaoSDK()
        {
            if (this._configAmbienteSDK == null)
                throw new Exception("Nenhuma configuração de ambiente fornecida ao amiTAX - SDK.");

            if (string.IsNullOrEmpty(this._configAmbienteSDK.Token))
                throw new Exception("Nenhum 'token' de integração fornecido ao amiTAX - SDK.");

            if (string.IsNullOrEmpty(this._configAmbienteSDK.URL))
                throw new Exception("Nenhuma 'URL' de conexão fornecido ao amiTAX - SDK.");
        }


    }
}