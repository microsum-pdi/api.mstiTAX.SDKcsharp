using api.mstiTAX.SDK.csharp.Enums;
using Newtonsoft.Json;

namespace api.mstiTAX.SDK.csharp.ViewModels.Shared
{
    public class EntidadeComercialVM
    {

        [JsonProperty(Order = 1)]
        public EUF? UF { get; set; }

        /// <summary> 
        /// Contribuinte do ICMS
        /// 
        /// <para>Sim/Não</para> 
        /// </summary> 
        [JsonProperty(Order = 2)]
        public string? ContribuinteICMS { get; set; }

        /// <summary> 
        /// Código de Regime Tributário
        /// 
        /// <para>1 - Simples Nacional</para> 
        /// <para>2 - Simples Nacional, excesso sublimite de receita bruta</para> 
        /// <para>3 - Regime Normal</para> 
        /// </summary> 
        [JsonProperty(Order = 3)]
        public int? RegimeTributario { get; set; }

        /// <summary> 
        /// Lucro Real ou Presumido Cumulativo
        /// 
        /// <para>Indica que a empresa é optante do "Lucro Real ou Presumido Cumulativo"</para> 
        /// <para>Utilizada no cálculo do PIS e da COFINS. Informação opcional somente quando o destinatário for pessoa física.</para> 
        /// <para>Sim/Não</para> 
        /// </summary> 
        [JsonProperty(Order = 4)]
        public string? LucroRealCumulativo { get; set; }

        /// <summary> 
        /// Lucro Real Não Cumulativo
        /// 
        /// <para>Indica que a empresa é optante do "Lucro Real Não Cumulativo"</para> 
        /// <para>Utilizada no cálculo do PIS e da COFINS. Informação opcional somente quando o destinatário for pessoa física.</para> 
        /// <para>Sim/Não</para> 
        /// </summary> 
        [JsonProperty(Order = 5)]
        public string? LucroRealNaoCumulativo { get; set; }

        /// <summary> 
        /// Contribuinte industrial ou equiparado
        /// 
        /// <para>utilizada para o cálculo do IPI. Informação opcional somente quando o destinatário for pessoa física.</para> 
        /// <para>Sim/Não</para> 
        /// </summary> 
        [JsonProperty(Order = 6)]
        public string? IndustrialOuEquiparado { get; set; }

        /// <summary> 
        /// Indicador da IE do Destinatário
        /// 
        /// <para>1 - Contribuinte ICMS</para> 
        /// <para>2 - Contribuinte isento de Inscrição no cadastro de Contribuintes do ICMS</para> 
        /// <para>9 - Não Contribuinte, que pode ou não possuir Inscrição Estadual no Cadastro de Contribuintes do ICMS</para> 
        /// </summary> 
        [JsonProperty(Order = 7)]
        public int? IndIEDest { get; set; }

        /// <summary>
        /// Alíquota aplicável de cálculo do crédito (Simples Nacional) 
        /// </summary>
        [JsonProperty(Order = 8)]
        public decimal? pCredSN { get; set; }

        /// <summary>
        /// Campos adicionais do emitente da operação comercial, para os quais, poderão ser criadas regras 
        /// </summary>
        [JsonProperty(Order = 9)]
        public List<CampoAdicionalVM>? CamposAdicionais { get; set; }
    }
}
