namespace api.mstiTAX.SDK.csharp.ViewModels.Config
{
    public class ConfigAmbienteSDK
    {
        public ConfigAmbienteSDK()
        {
            Token = "E4696408AE3810EE66C261AAD9C47B4EC27037186A693665B724518908986853";
            URL = "http://192.168.1.250:9204/api.mstiTAX";
        }

        public ConfigAmbienteSDK(string token, string url)
        {
            Token = token;
            URL = url;
        }

        public string Token { get; set; }

        public string URL { get; set; }
    }
}
