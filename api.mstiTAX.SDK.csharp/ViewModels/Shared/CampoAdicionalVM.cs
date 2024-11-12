using api.mstiTAX.SDK.csharp.Enums;
using api.mstiTAX.SDK.csharp.Extensions;
using api.mstiTAX.SDK.csharp.Resources;
using api.mstiTAX.SDK.csharp.ViewModels.Notifications;
using Newtonsoft.Json;
using System.Runtime.InteropServices;

namespace api.mstiTAX.SDK.csharp.ViewModels.Shared
{
    [ComVisible(true)]
    [ClassInterface(ClassInterfaceType.AutoDual)]
    [AutoGuid]
    public class CampoAdicionalVM : TaxNotificavel
    {
        public CampoAdicionalVM(string Campo, string Valor, TaxETipoDados Tipo)
        {
            this.Campo = Campo;
            this.Tipo = Tipo;
            this.Valor = Valor;

            ExecutaValidacoes();
        }

        private void ExecutaValidacoes()
        {
            if (string.IsNullOrEmpty(Campo))
            {
                AddNotification("CamposAdicionais.Campo (" + Campo + ")", TaxResources.CampoAdicionalCampoNaoPreenchido);
            }

            if (Tipo == null)
            {
                AddNotification("CamposAdicionais.Tipo (" + Tipo + ")", TaxResources.CampoAdicionalTipoNaoPreenchido);
            }

            if (Tipo == TaxETipoDados.Numerico)
            {
                if (string.IsNullOrEmpty(Valor) || Valor.IsNumeric() == false)
                {
                    AddNotification("CamposAdicionais.Valor (" + Valor + ")", TaxResources.CampoAdicionalValorNaoPreenchido);
                }
            }
            else if (Tipo == TaxETipoDados.Texto)
            {
                if (string.IsNullOrEmpty(Valor))
                {
                    AddNotification("CamposAdicionais.Valor (" + Valor + ")", TaxResources.CampoAdicionalValorNaoPreenchido);
                }
            }
            else
            {
                AddNotification("CamposAdicionais.Valor (" + Valor + ")", TaxResources.CampoAdicionalTipoIncorreto);
            }
        }

        /// <summary>
        /// Nome do campo adicional
        /// </summary>
        [JsonProperty(Order = 1)]
        public string Campo { get; set; }

        [JsonProperty(Order = 2)]
        public TaxETipoDados Tipo { get; set; }

        /// <summary>
        /// Valor do campo adicional
        /// </summary>
        [JsonProperty(Order = 3)]
        public string Valor { get; set; }
    }
}