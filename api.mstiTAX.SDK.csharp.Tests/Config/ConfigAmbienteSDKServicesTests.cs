using api.mstiTAX.SDK.csharp.Services.Config;
using api.mstiTAX.SDK.csharp.Services.Config.ViewModels.Input;

namespace api.mstiTAX.SDK.csharp.Tests.Config
{
    public class ConfigAmbienteSDKServicesTests
    {
        public ConfigAmbienteSDKServicesTests()
        { }

        [Fact]
        public void ConfigAmbiente()
        {
            ConfigAmbienteSDKServices.ConfiguraAmbiente(
                new ConfigAmbienteSDK("2ad82c82c282e816cac0a978dac9fdc534b46bf7", "http://192.168.1.250:9204/api.mstiTAX"));

            Assert.NotNull(ConfigAmbienteSDKServices.configAmbienteSDK);
        }
    }
}
