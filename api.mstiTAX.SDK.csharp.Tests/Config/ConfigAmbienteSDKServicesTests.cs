using api.mstiTAX.SDK.csharp.Enums;
using api.mstiTAX.SDK.csharp.Services.Config;
using api.mstiTAX.SDK.csharp.Services.Config.ViewModels.Input;
using api.mstiTAX.SDKcsharp.ViewModels;

namespace api.mstiTAX.SDK.csharp.Tests.Config
{
    public class ConfigAmbienteSDKServicesTests
    {
        public ConfigAmbienteSDKServicesTests()
        { }

        [Fact]
        public async void TesteConfiguracaoDoAmbienteComSucesso()
        {
            ResultVM<string> resultConfig = await ConfigAmbienteSDKServices.ConfiguraAmbiente(
                new ConfigAmbienteSDK("2ad82c82c282e816cac0a978dac9fdc534b46bf7", "http://192.168.1.250:9204/api.mstiTAX"));

            Assert.Equal(EHttpStatusCode.OK, resultConfig.HttpStatusCode);
        }

        [Fact]
        public async void TesteConfiguracaoDoAmbienteComFalha()
        {
            ResultVM<string> resultConfig = await ConfigAmbienteSDKServices.ConfiguraAmbiente(
                new ConfigAmbienteSDK("2ad82c82c282e816cac0a978dac9fdc534b46bf9", "http://192.168.1.250:9204/api.mstiTAX"));

            Assert.NotEqual(EHttpStatusCode.OK, resultConfig.HttpStatusCode);
        }
    }
}
