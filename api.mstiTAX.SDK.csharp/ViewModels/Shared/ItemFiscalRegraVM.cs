using api.mstiTAX.SDK.csharp.Extensions;
using api.mstiTAX.SDK.csharp.Resources;
using api.mstiTAX.SDK.csharp.ViewModels.Notifications;
using Newtonsoft.Json;

namespace api.mstiTAX.SDK.csharp.ViewModels.Shared
{
    /// <summary>
    /// Item fiscal, para o qual a regra deverá ser aplicada (opcional)
    /// </summary>
    public class ItemFiscalRegraVM : TaxNotificavel
    {
        public ItemFiscalRegraVM(string NCM)
        {
            this.NCM = NCM;
            ExecutaValidacoes();
        }

        private void ExecutaValidacoes()
        {
            if (!string.IsNullOrEmpty(NCM) && (NCM.Length != 8 || !NCM.IsNumeric()))
            {
                AddNotification("NCM ('" + NCM + "')", TaxResources.ItemComercialNCMPreenchidoIncorretamente);
            }
        }

        /// <summary>
        /// NCM - Nomenclatura Comum no Mercosul
        /// </summary>
        [JsonProperty(Order = 1)]
        public string NCM { get; set; }

        /// <summary>
        /// Verifica se pelo menos um campo do objeto (this) está preenchido
        /// </summary>
        /// <returns></returns>
        public bool AlgumCampoPreenchido()
        {
            if (!string.IsNullOrEmpty(NCM)) return true;
            return false;
        }
    }
}