using api.mstiTAX.SDK.csharp.ViewModels.Notifications;
using NJsonSchema.Annotations;

namespace api.mstiTAX.SDK.csharp.ViewModels.Shared
{
    [JsonSchemaExtensionData("example",
@"{
    ""TokenIBPT"": ""SDimwr16_FfxuWCrwaceaAHAxBxhYWjH-0svqXGYWN3sXxNq6qUlX0c1vEjG35Mx""
}")]
    public class ConfiguracoesTaxVM : TaxNotificavel
    {
        /// <summary>
        /// Token usado para conexão à API IBPT (De Olho no Imposto)
        /// 
        /// </summary>
        /// <remarks>
        /// Para consumir a API IBPT De Olho no Imposto, é necessário fazer o cadastro em: https://deolhonoimposto.ibpt.org.br/Usuario/CriarConta
        /// 
        /// E depois incluir uma empresa. Após isso, um token de acesso é disponibilizado em: https://deolhonoimposto.ibpt.org.br/Empresa
        /// </remarks>
        public string TokenIBPT { get; set; }
    }
}
