using api.mstiTAX.SDK.csharp.Services.Config;
using api.mstiTAX.SDK.csharp.ViewModels.Config;

namespace api.mstiTAX.SDK.csharp.Tests
{
    public class SharedTests
    {
        public static void ConfiguraAmbienteSDK()
        {
            _ = ConfigAmbienteSDKServices.ConfiguraAmbiente(
                new ConfigAmbienteSDK("2ad82c82c282e816cac0a978dac9fdc534b46bf7", 
                "http://192.168.1.250:9204/api.mstiTAX"));
        }
    }
}
