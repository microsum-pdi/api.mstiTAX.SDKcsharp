using NJsonSchema.Annotations;
using System.Runtime.InteropServices;

namespace api.mstiTAX.SDK.csharp.ViewModels.Shared
{
    [JsonSchemaExtensionData("example",
@"{
    ""TokenIBPT"": ""SDimwr16_FfxuWCrwaceaAHAxBxhYWjH-0svqXGYWN3sXxNq6qUlX0c1vEjG35Mx""
}")]
    [ComVisible(true)]
    [ClassInterface(ClassInterfaceType.AutoDual)]
    [AutoGuid]
    public class ConfiguracoesTaxVM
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
