using api.mstiTAX.SDK.csharp.Enums;
using api.mstiTAX.SDK.csharp.Services.Config;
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
            var ambiente = new ConfigAmbienteSDK("2ad82c82c282e816cac0a978dac9fdc534b46bf7", "http://192.168.1.250:9204/api.mstiTAX");
            HealthCheckServices _healthCheckService = new(ambiente);

            TaxResultVM<string> resultConfig = await _healthCheckService.HealthCheck();

            Assert.Equal(TaxEHttpStatusCode.OK, resultConfig.HttpStatusCode);
        }

        [Fact]
        public async void TesteConfiguracaoDoAmbienteComFalha()
        {
            var ambiente = new ConfigAmbienteSDK("2ad82c82c282e816cac0a978dac9fdc534b46bf9", "http://192.168.1.250:9204/api.mstiTAX");
            HealthCheckServices _healthCheckService = new(ambiente);

            TaxResultVM<string> resultConfig = await _healthCheckService.HealthCheck();

            Assert.NotEqual(TaxEHttpStatusCode.OK, resultConfig.HttpStatusCode);
        }
    }
}
