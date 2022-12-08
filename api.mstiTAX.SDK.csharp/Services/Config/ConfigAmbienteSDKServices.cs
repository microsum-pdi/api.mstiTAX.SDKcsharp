using api.mstiTAX.SDK.csharp.Services.Config.ViewModels.Input;

namespace api.mstiTAX.SDK.csharp.Services.Config
{
    public static class ConfigAmbienteSDKServices
    {
        public static ConfigAmbienteSDK configAmbienteSDK {get;private set;}

        public static void ConfiguraAmbiente(ConfigAmbienteSDK config)
        {
            config.Token ??= "E4696408AE3810EE66C261AAD9C47B4EC27037186A693665B724518908986853";
            config.URL ??= "http://192.168.1.250:9204/api.mstiTAX";

            configAmbienteSDK = config;
        }

    }
}
