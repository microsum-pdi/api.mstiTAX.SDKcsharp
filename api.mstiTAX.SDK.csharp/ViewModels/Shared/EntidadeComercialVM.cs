using api.mstiTAX.SDK.csharp.Enums;
using Newtonsoft.Json;
using System.Runtime.InteropServices;

namespace api.mstiTAX.SDK.csharp.ViewModels.Shared
{
    [ComVisible(true)]
    [ClassInterface(ClassInterfaceType.AutoDual)]
    [AutoGuid]
    public class EntidadeComercialVM
    {
        public EntidadeComercialVM(
                TaxEUF? UF,
                string ContribuinteICMS,
                int? RegimeTributario,
                string LucroRealCumulativo,
                string LucroRealNaoCumulativo,
                string IndustrialOuEquiparado,
                int? IndIEDest,
                decimal? pCredSN,
                CampoAdicionalVM[] CamposAdicionais
            )
        {
            this.UF = UF;
            this.ContribuinteICMS = ContribuinteICMS;
            this.RegimeTributario = RegimeTributario;
            this.LucroRealCumulativo = LucroRealCumulativo;
            this.LucroRealNaoCumulativo = LucroRealNaoCumulativo;
            this.IndustrialOuEquiparado = IndustrialOuEquiparado;
            this.IndIEDest = IndIEDest;
            this.pCredSN = pCredSN;
            this.CamposAdicionais = CamposAdicionais;
        }

        [JsonProperty(Order = 1)]
        public TaxEUF? UF { get; set; }

        /// <summary> 
        /// Contribuinte do ICMS
        /// 
        /// <para>Sim/Não</para> 
        /// </summary> 
        [JsonProperty(Order = 2)]
        public string ContribuinteICMS { get; set; }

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
        /// <para>Utilizado no cálculo do PIS e da COFINS</para> 
        /// <para>Sim/Não</para> 
        /// </summary> 
        [JsonProperty(Order = 4)]
        public string LucroRealCumulativo { get; set; }

        /// <summary> 
        /// Lucro Real Não Cumulativo
        /// 
        /// <para>Indica que a empresa é optante do "Lucro Real Não Cumulativo"</para> 
        /// <para>Utilizado no cálculo do PIS e da COFINS</para> 
        /// <para>Sim/Não</para> 
        /// </summary> 
        [JsonProperty(Order = 5)]
        public string LucroRealNaoCumulativo { get; set; }

        /// <summary> 
        /// Contribuinte industrial ou equiparado
        /// 
        /// <para>Ativa o cálculo do IPI</para> 
        /// <para>Sim/Não</para> 
        /// </summary> 
        [JsonProperty(Order = 6)]
        public string IndustrialOuEquiparado { get; set; }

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
        public CampoAdicionalVM[] CamposAdicionais { get; set; }

        /// <summary>
        /// Verifica se pelo menos um campo do objeto (this) está preenchido
        /// </summary>
        /// <returns></returns>
        public bool AlgumCampoPreenchido()
        {
            if (UF != null) return true;
            if (!string.IsNullOrEmpty(ContribuinteICMS)) return true;
            if (RegimeTributario != null) return true;
            if (!string.IsNullOrEmpty(LucroRealCumulativo)) return true;
            if (!string.IsNullOrEmpty(LucroRealNaoCumulativo)) return true;
            if (!string.IsNullOrEmpty(IndustrialOuEquiparado)) return true;
            if (IndIEDest != null) return true;
            if (pCredSN != null) return true;

            return false;
        }
    }
}