using api.mstiTAX.SDK.csharp.ViewModels;
using api.mstiTAX.SDK.csharp.ViewModels.Config;
using api.mstiTAX.SDK.csharp.ViewModels.Shared;

namespace api.mstiTAX.SDK.csharp.Services.Config
{
    public class ConfigAmbienteSDKServices
    {
        private ConfigAmbienteSDK _configAmbienteSDK;
        private ConfigAmbienteAPITAXServices _TAXServices;

        public ConfigAmbienteSDKServices(ConfigAmbienteSDK configAmbienteSDK)
        {
            _configAmbienteSDK = configAmbienteSDK;
            _TAXServices       = new(_configAmbienteSDK);
        }
        
        public async Task<ResultVM<ConfiguracoesTAXVM>> ObtemConfiguracoes()
        {
            return await this._TAXServices.ObtemConfiguracoes();
        }

        public async Task<ResultVM<ConfiguracoesTAXVM>> AtualizaConfiguracoes(ConfiguracoesTAXVM entidade)
        {
            return await this._TAXServices.AtualizaConfiguracoes(entidade);
        }
    }
}
