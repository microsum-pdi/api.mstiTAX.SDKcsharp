using api.mstiTAX.SDK.csharp.Enums;
using api.mstiTAX.SDK.csharp.Services.HealthCheck;
using api.mstiTAX.SDK.csharp.ViewModels;
using api.mstiTAX.SDK.csharp.ViewModels.Config;

namespace api.mstiTAX.SDK.csharp.Tests.Config
{
    public class ConfigAmbienteSDKServicesTests
    {
        public ConfigAmbienteSDKServicesTests()
        { }

        [Fact]
        public async void TesteConfiguracaoDoAmbienteComSucesso()
        {
            HealthCheckServices _healthCheckService = new(new ConfigAmbienteSDK(Token, URL));

            TaxResultVM<string> resultConfig = await _healthCheckService.HealthCheck();

            Assert.Equal(TaxEHttpStatusCode.OK, resultConfig.HttpStatusCode);
        }

        [Fact]
        public async void TesteConfiguracaoDoAmbienteComFalha()
        {
            HealthCheckServices _healthCheckService = new(new ConfigAmbienteSDK(Token, URL));

            TaxResultVM<string> resultConfig = await _healthCheckService.HealthCheck();

            Assert.Equal(TaxEHttpStatusCode.OK, resultConfig.HttpStatusCode);
        }
    }
}
