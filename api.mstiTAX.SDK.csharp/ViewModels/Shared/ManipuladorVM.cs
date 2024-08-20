using api.mstiTAX.SDK.csharp.Resources;
using api.mstiTAX.SDK.csharp.ViewModels.Notifications;
using Newtonsoft.Json;

namespace api.mstiTAX.SDK.csharp.ViewModels.Shared
{
    /// <summary>
    /// Representa uma ação de manipulação que pode ser executada em um DF-e
    /// </summary>
    public class ManipuladorVM : TaxNotificavel
    {
        public ManipuladorVM(string Campo, string Valor)
        {
            this.Campo = Campo;
            this.Valor = Valor;

            ExecutaValidacoes();
        }

        private void ExecutaValidacoes()
        {
            if (string.IsNullOrEmpty(Campo))
            {
                AddNotification("Manipulador.Campo ('')", TaxResources.ManipuladorCampoNaoPreenchido);
            }

            if (string.IsNullOrEmpty(Valor))
            {
                AddNotification("Manipulador.Valor ('')", TaxResources.ManipuladorValorNaoPreenchido);
            }
            else
            {
                if (Valor.Contains("="))
                {
                    AddNotification("Manipulador.Valor (" + Valor + ")", TaxResources.ManipuladorValorCaracterInvalido);
                }
            }
        }

        /// <summary>
        /// Caminho do nó do JSON a ser modificado
        /// </summary>
        [JsonProperty(Order = 1)]
        public string Campo { get; set; }

        /// <summary> 
        /// Valor a ser aplicado no nó do JSON 
        /// <para></para> 
        /// <para>Podem ser enviados valores nos seguintes formatos:</para> 
        /// <para></para> 
        /// <para>Ex. 1: Valor(abc)</para> 
        /// <para>       O valor 'abc' será aplicado, ao processar o manipulador</para> 
        /// <para></para> 
        /// <para>Ex. 2: Funcao(Emitente.pCredSN)</para> 
        /// <para>       O valor do campo 'Emitente.pCredSN' da operação comercial, será aplicado, ao processar o manipulador</para> 
        /// <para></para> 
        /// <para>Ex. 3: Formula(MSTI-Cálculo Crédito Simples Nacional)</para> 
        /// <para>       A fórmula de nome 'MSTI-Cálculo Crédito Simples Nacional' será utilizada para obter o valor a ser aplicado no manipulador</para> 
        /// <para></para> 
        /// </summary> 
        [JsonProperty(Order = 2)]
        public string Valor { get; set; }
    }
}