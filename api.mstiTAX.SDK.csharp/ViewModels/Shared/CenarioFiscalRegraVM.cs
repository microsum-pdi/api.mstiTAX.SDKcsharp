using Newtonsoft.Json;

namespace api.mstiTAX.SDK.csharp.ViewModels.Shared
{
    /// <summary>
    /// Cenário fiscal armazenado dentro das regras tributárias
    /// A validação aqui é mais simples, pois podem ser armazenadas regras genéricas 
    /// onde a maioria dos atributos podem ser nulos
    /// </summary>
    public class CenarioFiscalRegraVM
    {
        [JsonProperty(Order = 1)]
        public EntidadeComercialRegraFiscalVM Emitente { get; set; }

        [JsonProperty(Order = 2)]
        public EntidadeComercialRegraFiscalVM Destinatario { get; set; }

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

        /// <summary>
        /// Verifica se pelo menos um campo do objeto (this) está preenchido
        /// </summary>
        /// <returns></returns>
        public bool AlgumCampoPreenchido()
        {
            if (FinNFe != null) return true;
            if (Destinacao != null) return true;
            if (LocalDestinacao != null) return true;
            if (Operacao != null) return true;
            if (!string.IsNullOrEmpty(OperacaoInternacional)) return true;
            if (!string.IsNullOrEmpty(NaturezaDaOperacao)) return true;
            if (Emitente != null && Emitente.AlgumCampoPreenchido()) return true;
            if (Destinatario != null && Destinatario.AlgumCampoPreenchido()) return true;

            return false;
        }
    }
}