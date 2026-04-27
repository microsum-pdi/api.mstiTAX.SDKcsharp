using Newtonsoft.Json;
using System.Runtime.InteropServices;

namespace api.mstiTAX.SDK.csharp.ViewModels.NFSe
{
    /// <summary>
    /// Operação fiscal que originará a nota fiscal
    /// </summary>
    [ComVisible(true)]
    [ClassInterface(ClassInterfaceType.AutoDual)]
    [AutoGuid]
    public class OperacaoFiscalNFSeVM
    {
        /// <summary>
        /// Informações fiscais dos produtos e serviços
        /// </summary>
        [JsonProperty(Order = 1)]
        public ItemFiscalNFSeVM[] Itens { get; set; } = new ItemFiscalNFSeVM[0];

        /// <summary>
        /// Totalizadores da operação fiscal
        /// </summary>
        [JsonProperty(Order = 2)]
        public TotalNFSe Total { get; set; } = new TotalNFSe();
    }

    [ComVisible(true)]
    [ClassInterface(ClassInterfaceType.AutoDual)]
    [AutoGuid]
    public class TotalNFSe
    {
        /// <summary>
        /// Valor da base de cálculo do ISSQN
        /// </summary>
        [JsonProperty(PropertyName = "@Total_trib_tribMun_vBCISSQN")]
        public double @Total_trib_tribMun_vBCISSQN { get; set; }

        /// <summary>
        /// Valor do ISSQN
        /// </summary>
        [JsonProperty(PropertyName = "@Total_trib_tribMun_vISSQN")]
        public double @Total_trib_tribMun_vISSQN { get; set; }

        /// <summary>
        /// Valor de redução da base de cálculo do benefício municipal
        /// </summary>
        [JsonProperty(PropertyName = "@Total_trib_tribMun_BM_vRedBCBM")]
        public double @Total_trib_tribMun_BM_vRedBCBM { get; set; }

        /// <summary>
        /// Valor da Base de Cálculo do PIS/COFINS
        /// </summary>
        [JsonProperty(PropertyName = "@Total_trib_tribFed_piscofins_vBCPisCofins")]
        public double @Total_trib_tribFed_piscofins_vBCPisCofins { get; set; }

        /// <summary>
        /// Valor do PIS
        /// </summary>
        [JsonProperty(PropertyName = "@Total_trib_tribFed_piscofins_vPis")]
        public double @Total_trib_tribFed_piscofins_vPis { get; set; }

        /// <summary>
        /// Valor da COFINS
        /// </summary>
        [JsonProperty(PropertyName = "@Total_trib_tribFed_piscofins_vCofins")]
        public double @Total_trib_tribFed_piscofins_vCofins { get; set; }

        /// <summary>
        /// Valor da Retenção da Contribuição Previdenciária (INSS)
        /// </summary>
        [JsonProperty(PropertyName = "@Total_trib_tribFed_vRetCP")]
        public double @Total_trib_tribFed_vRetCP { get; set; }

        /// <summary>
        /// Valor da Retenção do Imposto de Renda Retido na Fonte (IRRF)
        /// </summary>
        [JsonProperty(PropertyName = "@Total_trib_tribFed_vRetIRRF")]
        public double @Total_trib_tribFed_vRetIRRF { get; set; }

        /// <summary>
        /// Valor da Retenção da Contribuição Social sobre o Lucro Líquido (CSLL)
        /// </summary>
        [JsonProperty(PropertyName = "@Total_trib_tribFed_vRetCSLL")]
        public double @Total_trib_tribFed_vRetCSLL { get; set; }

        /// <summary>
        /// Valor total de tributos federais (PIS/COFINS, INSS, IRRF, CSLL)
        /// </summary>
        [JsonProperty(PropertyName = "@Total_trib_totTrib_vTotTrib_vTotTribFed")]
        public double @Total_trib_totTrib_vTotTrib_vTotTribFed { get; set; }

        /// <summary>
        /// Valor total de tributos estaduais
        /// </summary>
        [JsonProperty(PropertyName = "@Total_trib_totTrib_vTotTrib_vTotTribEst")]
        public double @Total_trib_totTrib_vTotTrib_vTotTribEst { get; set; }

        /// <summary>
        /// Valor total de tributos municipais (ISSQN)
        /// </summary>
        [JsonProperty(PropertyName = "@Total_trib_totTrib_vTotTrib_vTotTribMun")]
        public double @Total_trib_totTrib_vTotTrib_vTotTribMun { get; set; }
    }

    [ComVisible(true)]
    [ClassInterface(ClassInterfaceType.AutoDual)]
    [AutoGuid]
    public class ItemFiscalNFSeVM
    {
        /// <summary>
        /// Número sequencial do item fiscal
        /// </summary>
        [JsonProperty(Order = 1)]
        public int Item { get; set; }

        [JsonProperty(Order = 3)]
        public ImpostoNFSeVM Imposto { get; set; } = new ImpostoNFSeVM();
    }

    [ComVisible(true)]
    [ClassInterface(ClassInterfaceType.AutoDual)]
    [AutoGuid]
    public class ImpostoNFSeVM
    {
        public VariaveisFiscaisNFSeVM VariaveisFiscais { get; set; } = new VariaveisFiscaisNFSeVM();
    }

    [ComVisible(true)]
    [ClassInterface(ClassInterfaceType.AutoDual)]
    [AutoGuid]
    public class VariaveisFiscaisNFSeVM
    {
        /// <summary> 
        /// Indicador da forma de tributação do ISSQN
        /// <para></para>
        /// 
        /// <para>1 - Operação tributável</para> 
        /// <para>2 - Exportação de serviço</para> 
        /// <para>3 - Não incidência</para> 
        /// <para>4 - Imunidade</para> 
        /// </summary> 
        [JsonProperty(PropertyName = "@trib_tribMun_tribISSQN")]
        public string @trib_tribMun_tribISSQN { get; set; }
        /// <summary>
        /// Tipo de benefício municipal
        /// <para></para>
        /// 
        /// <para>1 - Alíquota diferenciada</para>
        /// <para>2 - Redução da base de cálculo</para>
        /// <para>3 - Isenção</para>
        /// </summary>
        [JsonProperty(PropertyName = "@trib_tribMun_BM_tpBM")]
        public string @trib_tribMun_BM_tpBM { get; set; }

        /// <summary>
        /// Número do processo que concede o benefício municipal. 14 dígitos numéricos
        /// </summary>
        [JsonProperty(PropertyName = "@trib_tribMun_BM_nBM")]
        public string @trib_tribMun_BM_nBM { get; set; }

        /// <summary>
        /// Percentual de redução da base de cálculo do benefício municipal
        /// </summary>
        [JsonProperty(PropertyName = "@trib_tribMun_BM_pRedBCBM")]
        public double @trib_tribMun_BM_pRedBCBM { get; set; }

        /// <summary>
        /// Valor de redução da base de cálculo do benefício municipal
        /// </summary>
        [JsonProperty(PropertyName = "@trib_tribMun_BM_vRedBCBM")]
        public double @trib_tribMun_BM_vRedBCBM { get; set; }

        /// <summary>
        /// Tipo de suspensão da exigibilidade do ISSQN
        /// <para></para>
        /// 
        /// <para>1 - Decisão judicial</para>
        /// <para>2 - Processo administrativo</para>
        /// </summary>
        [JsonProperty(PropertyName = "@trib_tribMun_exigSusp_tpSusp")]
        public string @trib_tribMun_exigSusp_tpSusp { get; set; }

        /// <summary>
        /// Número do processo administrativo ou judicial que suspendeu a exigibilidade do ISSQN
        /// </summary>
        [JsonProperty(PropertyName = "@trib_tribMun_exigSusp_nProcesso")]
        public string @trib_tribMun_exigSusp_nProcesso { get; set; }

        /// <summary>
        /// Tipo de imunidade do ISSQN
        /// <para></para>
        /// 
        /// <para>0 - Não informado</para>
        /// <para>1 - Art 150, VI, a</para>
        /// <para>2 - Art 150, VI, b</para>
        /// <para>3 - Art 150, VI, c</para>
        /// <para>4 - Art 150, VI, d</para>
        /// </summary>
        [JsonProperty(PropertyName = "@trib_tribMun_tpImunidade")]
        public string @trib_tribMun_tpImunidade { get; set; }

        /// <summary>
        /// Alíquota do ISSQN (em percentual)
        /// </summary>
        [JsonProperty(PropertyName = "@trib_tribMun_pAliq")]
        public double @trib_tribMun_pAliq { get; set; }

        /// <summary>
        /// Tipo de retenção do ISSQN
        /// <para></para>
        /// 
        /// <para>1 - Não Retido</para>
        /// <para>2 - Retido pelo Tomador</para>
        /// <para>3 - Retido pelo Intermediário</para>
        /// </summary>
        [JsonProperty(PropertyName = "@trib_tribMun_tpRetISSQN")]
        public string @trib_tribMun_tpRetISSQN { get; set; }

        /// <summary>
        /// Valor da base de cálculo do ISSQN
        /// </summary>
        [JsonProperty(PropertyName = "@trib_tribMun_vBCISSQN")]
        public double @trib_tribMun_vBCISSQN { get; set; }

        /// <summary>
        /// Valor do ISSQN
        /// </summary>
        [JsonProperty(PropertyName = "@trib_tribMun_vISSQN")]
        public double @trib_tribMun_vISSQN { get; set; }

        /// <summary>
        /// Código de Situação Tributária (CST) do PIS/COFINS (00 a 09)
        /// </summary>
        [JsonProperty(PropertyName = "@trib_tribFed_piscofins_CST")]
        public string @trib_tribFed_piscofins_CST { get; set; }

        /// <summary>
        /// Valor da Base de Cálculo do PIS/COFINS
        /// </summary>
        [JsonProperty(PropertyName = "@trib_tribFed_piscofins_vBCPisCofins")]
        public double @trib_tribFed_piscofins_vBCPisCofins { get; set; }

        /// <summary>
        /// Alíquota do PIS (em percentual)
        /// </summary>
        [JsonProperty(PropertyName = "@trib_tribFed_piscofins_pAliqPis")]
        public double @trib_tribFed_piscofins_pAliqPis { get; set; }

        /// <summary>
        /// Alíquota da COFINS (em percentual)
        /// </summary>
        [JsonProperty(PropertyName = "@trib_tribFed_piscofins_pAliqCofins")]
        public double @trib_tribFed_piscofins_pAliqCofins { get; set; }

        /// <summary>
        /// Valor do PIS
        /// </summary>
        [JsonProperty(PropertyName = "@trib_tribFed_piscofins_vPis")]
        public double @trib_tribFed_piscofins_vPis { get; set; }

        /// <summary>
        /// Valor da COFINS
        /// </summary>
        [JsonProperty(PropertyName = "@trib_tribFed_piscofins_vCofins")]
        public double @trib_tribFed_piscofins_vCofins { get; set; }

        /// <summary>
        /// Tipo de retenção do PIS/COFINS
        /// <para></para>
        /// 
        /// <para>1 - Retido</para>
        /// <para>2 - Não Retido</para>
        /// </summary>
        [JsonProperty(PropertyName = "@trib_tribFed_piscofins_tpRetPisCofins")]
        public string @trib_tribFed_piscofins_tpRetPisCofins { get; set; }

        /// <summary>
        /// Valor da Retenção da Contribuição Previdenciária (INSS)
        /// </summary>
        [JsonProperty(PropertyName = "@trib_tribFed_vRetCP")]
        public double @trib_tribFed_vRetCP { get; set; }

        /// <summary>
        /// Valor da Retenção do Imposto de Renda Retido na Fonte (IRRF)
        /// </summary>
        [JsonProperty(PropertyName = "@trib_tribFed_vRetIRRF")]
        public double @trib_tribFed_vRetIRRF { get; set; }

        /// <summary>
        /// Valor da Retenção da Contribuição Social sobre o Lucro Líquido (CSLL)
        /// </summary>
        [JsonProperty(PropertyName = "@trib_tribFed_vRetCSLL")]
        public double @trib_tribFed_vRetCSLL { get; set; }

        /// <summary>
        /// Percentual total de tributos federais
        /// </summary>
        [JsonProperty(PropertyName = "@trib_totTrib_pTotTrib_pTotTribFed")]
        public double @trib_totTrib_pTotTrib_pTotTribFed { get; set; }

        /// <summary>
        /// Percentual total de tributos estaduais
        /// </summary>
        [JsonProperty(PropertyName = "@trib_totTrib_pTotTrib_pTotTribEst")]
        public double @trib_totTrib_pTotTrib_pTotTribEst { get; set; }

        /// <summary>
        /// Percentual total de tributos municipais
        /// </summary>
        [JsonProperty(PropertyName = "@trib_totTrib_pTotTrib_pTotTribMun")]
        public double @trib_totTrib_pTotTrib_pTotTribMun { get; set; }

        /// <summary>
        /// Percentual do valor total de tributos para o Simples Nacional
        /// </summary>
        [JsonProperty(PropertyName = "@trib_totTrib_pTotTribSN")]
        public double @trib_totTrib_pTotTribSN { get; set; }

        /// <summary>
        /// Valor total de tributos federais (PIS/COFINS, INSS, IRRF, CSLL)
        /// </summary>
        [JsonProperty(PropertyName = "@trib_totTrib_vTotTrib_vTotTribFed")]
        public double @trib_totTrib_vTotTrib_vTotTribFed { get; set; }

        /// <summary>
        /// Valor total de tributos estaduais
        /// </summary>
        [JsonProperty(PropertyName = "@trib_totTrib_vTotTrib_vTotTribEst")]
        public double @trib_totTrib_vTotTrib_vTotTribEst { get; set; }

        /// <summary>
        /// Valor total de tributos municipais (ISSQN)
        /// </summary>
        [JsonProperty(PropertyName = "@trib_totTrib_vTotTrib_vTotTribMun")]
        public double @trib_totTrib_vTotTrib_vTotTribMun { get; set; }

        #region IBSCBS
        /// <summary>
        /// Código de Situação Tributária do IBS e da CBS
        /// </summary>
        [JsonProperty(PropertyName = "@IBSCBS_Valores_Trib_gIBSCBS_CST")]
        public string @IBSCBS_Valores_Trib_gIBSCBS_CST { get; set; }

        /// <summary>
        /// Código de Classificação Tributária do IBS e da CBS
        /// </summary>
        [JsonProperty(PropertyName = "@IBSCBS_Valores_Trib_gIBSCBS_cClassTrib")]
        public string @IBSCBS_Valores_Trib_gIBSCBS_cClassTrib { get; set; }

        /// <summary>
        /// Código e classificação do crédito presumido: IBS e CBS
        /// </summary>
        [JsonProperty(PropertyName = "@IBSCBS_Valores_Trib_gIBSCBS_cCredPres")]
        public string @IBSCBS_Valores_Trib_gIBSCBS_cCredPres { get; set; }

        /// <summary>
        /// Código de Situação Tributária do IBS e da CBS de tributação regular
        /// </summary>
        [JsonProperty(PropertyName = "@IBSCBS_Valores_Trib_gIBSCBS_gTribRegular_CSTReg")]
        public string @IBSCBS_Valores_Trib_gIBSCBS_gTribRegular_CSTReg { get; set; }

        /// <summary>
        /// Código da Classificação Tributária do IBS e da CBS de tributação regular
        /// </summary>
        [JsonProperty(PropertyName = "@IBSCBS_Valores_Trib_gIBSCBS_gTribRegular_cClassTribReg")]
        public string @IBSCBS_Valores_Trib_gIBSCBS_gTribRegular_cClassTribReg { get; set; }

        /// <summary>
        /// Percentual de diferimento para o IBS estadual
        /// </summary>
        [JsonProperty(PropertyName = "@IBSCBS_Valores_Trib_gIBSCBS_gDif_pDifUF")]
        public double @IBSCBS_Valores_Trib_gIBSCBS_gDif_pDifUF { get; set; }

        /// <summary>
        /// Percentual de diferimento para o IBS municipal
        /// </summary>
        [JsonProperty(PropertyName = "@IBSCBS_Valores_Trib_gIBSCBS_gDif_pDifMun")]
        public double @IBSCBS_Valores_Trib_gIBSCBS_gDif_pDifMun { get; set; }

        /// <summary>
        /// Percentual de diferimento para a CBS         
        /// </summary>
        [JsonProperty(PropertyName = "@IBSCBS_Valores_Trib_gIBSCBS_gDif_pDifCBS")]
        public double @IBSCBS_Valores_Trib_gIBSCBS_gDif_pDifCBS { get; set; }
        #endregion

    }
}
