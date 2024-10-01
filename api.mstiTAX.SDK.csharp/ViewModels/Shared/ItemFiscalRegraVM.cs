using api.mstiTAX.SDK.csharp.Extensions;
using api.mstiTAX.SDK.csharp.Resources;
using api.mstiTAX.SDK.csharp.ViewModels.Notifications;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Linq;

namespace api.mstiTAX.SDK.csharp.ViewModels.Shared
{
    /// <summary>
    /// Item fiscal, para o qual a regra deverá ser aplicada (opcional)
    /// </summary>
    public class ItemFiscalRegraVM : TaxNotificavel
    {
        public ItemFiscalRegraVM(string NCM, List<string> ANP)
        {
            this.NCM = NCM;
            this.ANP = ANP;
            ExecutaValidacoes();
        }

        private void ExecutaValidacoes()
        {
            if (!string.IsNullOrEmpty(NCM) && (NCM.Length > 8 || !NCM.IsNumeric()))
            {
                AddNotification("NCM ('" + NCM + "')", TaxResources.NCMPreenchidoIncorretamente);
            }
        }

        /// <summary>
        /// NCM - Nomenclatura Comum no Mercosul
        /// </summary>
        [JsonProperty(Order = 1)]
        public string NCM { get; set; }

        /// <summary>
        /// ANP - Código do produto na Agência Nacional de Petróleo
        /// </summary>
        [JsonProperty(Order = 2)]
        public List<string> ANP { get; set; } = new List<string>();

        /// <summary>
        /// Verifica se pelo menos um campo do objeto (this) está preenchido
        /// </summary>
        /// <returns></returns>
        public bool AlgumCampoPreenchido()
        {
            if (!string.IsNullOrEmpty(NCM)) return true;
            if (ANP?.Any() ?? false) return true;
            return false;
        }
    }
}