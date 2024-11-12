using api.mstiTAX.SDK.csharp.ViewModels.Notifications;
using Newtonsoft.Json;
using System.Runtime.InteropServices;

namespace api.mstiTAX.SDK.csharp.ViewModels.Shared
{
    [ComVisible(true)]
    [ClassInterface(ClassInterfaceType.AutoDual)]
    [AutoGuid]
    public abstract class CenarioFiscalBaseVM : TaxNotificavel
    {
        public CenarioFiscalBaseVM(
            EntidadeComercialVM Emitente, EntidadeComercialVM Destinatario, 
            int? FinNFe,
            int? Destinacao, int? LocalDestinacao,
            int? Operacao, string OperacaoInternacional, 
            string NaturezaDaOperacao, 
            CampoAdicionalVM[] CamposAdicionais
            )
        {
            this.Emitente = Emitente;
            this.Destinatario = Destinatario;
            this.FinNFe = FinNFe;
            this.Destinacao = Destinacao;
            this.LocalDestinacao = LocalDestinacao;
            this.Operacao = Operacao;
            this.OperacaoInternacional = OperacaoInternacional;
            this.NaturezaDaOperacao = NaturezaDaOperacao;
            this.CamposAdicionais = CamposAdicionais;
        }

        [JsonProperty(Order = 1)]
        public EntidadeComercialVM Emitente { get; set; }

        [JsonProperty(Order = 2)]
        public EntidadeComercialVM Destinatario { get; set; }

        /// <summary> 
        /// Finalidade de emissão da NF-e
        /// 
        /// <para>1 - NF-e normal</para> 
        /// <para>2 - NF-e complementar</para> 
        /// <para>3 - NF-e de ajuste</para> 
        /// <para>4 - Devolução de mercadoria</para> 
        /// </summary> 
        [JsonProperty(Order = 3)]
        public int? FinNFe { get; set; }

        /// <summary> 
        /// Tipo de destinação das mercadorias
        /// 
        /// <para>1 - Comercio</para> 
        /// <para>2 - Consumo</para> 
        /// </summary> 
        [JsonProperty(Order = 4)]
        public int? Destinacao { get; set; }

        /// <summary> 
        /// Local de destinação das mercadorias (idDest)
        /// 
        /// <para>1 - Interna</para> 
        /// <para>2 - Interestadual</para> 
        /// <para>3 - Internacional</para> 
        /// </summary> 
        [JsonProperty(Order = 5)]
        public int? LocalDestinacao { get; set; }

        /// <summary> 
        /// Tipo de Operação
        /// 
        /// <para>0 - Entrada</para> 
        /// <para>1 - Saída</para> 
        /// </summary> 
        [JsonProperty(Order = 6)]
        public int? Operacao { get; set; }

        /// <summary>
        /// Indica se é uma importação ou uma devolução de importação
        /// 
        /// <para>Ativa as regras de cálculo do Imposto de Importação</para> 
        /// <para>Sim/Não</para> 
        /// </summary>
        [JsonProperty(Order = 7)]
        public string OperacaoInternacional { get; set; }

        /// <summary> 
        /// Natureza da operação
        /// </summary> 
        [JsonProperty(Order = 8)]
        public string NaturezaDaOperacao { get; set; }

        /// <summary>
        /// Campos adicionais do cabeçalho da operação comercial, para os quais, poderão ser criadas regras 
        /// </summary>
        [JsonProperty(Order = 9)]
        public CampoAdicionalVM[] CamposAdicionais { get; set; }
    }
}
