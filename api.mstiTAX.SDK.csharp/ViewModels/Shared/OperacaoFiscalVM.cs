using Newtonsoft.Json;
using System.Runtime.InteropServices;

namespace api.mstiTAX.SDK.csharp.ViewModels.Shared
{
    /// <summary>
    /// Operação fiscal que originará a nota fiscal
    /// </summary>
    [ComVisible(true)]
    [ClassInterface(ClassInterfaceType.AutoDual)]
    [AutoGuid]
    public class OperacaoFiscalVM
    {
        /// <summary>
        /// Informações fiscais dos produtos e serviços
        /// </summary>
        [JsonProperty(Order = 1)]
        public ItemFiscalVM[] Itens { get; set; } = new ItemFiscalVM[0];

        /// <summary>
        /// Totalizadores da operação fiscal
        /// </summary>
        [JsonProperty(Order = 2)]
        public Total Total { get; set; } = new Total();

        /// <summary>
        /// Informações adicionais da NF-e
        /// </summary>
        [JsonProperty(Order = 3)]
        public InfAdic infAdic { get; set; } = new InfAdic();
    }

    [ComVisible(true)]
    [ClassInterface(ClassInterfaceType.AutoDual)]
    [AutoGuid]
    public class InfAdic
    {
        [JsonProperty(Order = 0)]
        public string IBPT { get; set; }

        [JsonProperty(Order = 1)]
        public string infCpl { get; set; }
    }

    [ComVisible(true)]
    [ClassInterface(ClassInterfaceType.AutoDual)]
    [AutoGuid]
    public class Total
    {
        public ICMSTot ICMSTot { get; set; } = new ICMSTot();

        public ISSQNtot ISSQNtot { get; set; } = new ISSQNtot();

        public IBSCBSTot IBSCBSTot { get; set; } = new IBSCBSTot();

        /// <summary>
        /// @vNFTot - Valor total da NF-e com IBS / CBS / IS - vNFTot [W60]
        /// </summary>
        public double vNFTot { get; set; } = 0;

        public ISTot ISTot { get; set; } = new ISTot();
    }

    /// <summary>
    /// Grupo total do imposto seletivo	- ISTot [W31]
    /// </summary>
    [ComVisible(true)]
    [ClassInterface(ClassInterfaceType.AutoDual)]
    [AutoGuid]
    public class ISTot
    {
        /// <summary>
        /// @ISTot_vIS - Valor total do Imposto Seletivo - vIS [W33]
        /// </summary>
        public double vIS { get; set; } = 0;
    }

    /// <summary>
    /// Totais referentes ao ICMS
    /// </summary>
    [ComVisible(true)]
    [ClassInterface(ClassInterfaceType.AutoDual)]
    [AutoGuid]
    public class ICMSTot
    {
        /// <summary>
        /// @ICMSTot_vBC - Base de cálculo do ICMS [W03]
        /// </summary>
        public double vBC { get; set; } = 0;

        /// <summary>
        /// @ICMSTot_vICMS - Valor total do ICMS [W04]
        /// </summary>
        public double vICMS { get; set; } = 0;

        /// <summary>
        /// @ICMSTot_vICMSDeson - Valor total do ICMS desonerado [W04a]
        /// </summary>
        public double vICMSDeson { get; set; } = 0;

        /// <summary>
        /// @ICMSTot_vFCPUFDest - Valor total do ICMS relativo ao Fundo de Combate à Pobreza (FCP) para a UF de destino [W04c]
        /// </summary>
        public double vFCPUFDest { get; set; }

        /// <summary>
        /// @ICMSTot_vICMSUFDest - Valor total do ICMS de partilha para a UF do destinatário [W04e]
        /// </summary>
        public double vICMSUFDest { get; set; }

        /// <summary>
        /// @ICMSTot_vICMSUFRemet - Valor total do ICMS de partilha para a UF do remetente [W04g]
        /// </summary>
        public double vICMSUFRemet { get; set; }

        /// <summary>
        /// @ICMSTot_vFCP - Valor total do FCP (Fundo de Combate à Pobreza) [W04h]
        /// </summary>
        public double vFCP { get; set; } = 0;

        /// <summary>
        /// @ICMSTot_vBCST - Base de cálculo do ICMS de Substituição Tributária [W05]
        /// </summary>
        public double vBCST { get; set; } = 0;

        /// <summary>
        /// @ICMSTot_vST - Valor total do ICMS de Substituição Tributária [W06]
        /// </summary>
        public double vST { get; set; } = 0;

        /// <summary>
        /// @ICMSTot_vFCPST - Valor total do FCP (Fundo de Combate à Pobreza) retido por substituição tributária [W06a]
        /// </summary>
        public double vFCPST { get; set; } = 0;

        /// <summary>
        /// @ICMSTot_vFCPSTRet - Valor total do FCP (Fundo de Combate à Pobreza) retido anteriormente por substituição tributária [W06b]
        /// </summary>
        public double vFCPSTRet { get; set; } = 0;

        /// <summary>
        /// @ICMSTot_qBCMono - Valor total da quantidade tributada do ICMS monofásico próprio [W06b.1]
        /// </summary>
        public double qBCMono { get; set; } = 0;

        /// <summary>
        /// @ICMSTot_vICMSMono - Valor total do ICMS monofásico próprio [W06c]
        /// </summary>
        public double vICMSMono { get; set; } = 0;

        /// <summary>
        /// @ICMSTot_qBCMonoReten - Valor total da quantidade tributada do ICMS monofásico sujeito a retenção [W06c.1]
        /// </summary>
        public double qBCMonoReten { get; set; } = 0;

        /// <summary>
        /// @ICMSTot_vICMSMonoReten - Valor total do ICMS monofásico sujeito a retenção [W06d]
        /// </summary>
        public double vICMSMonoReten { get; set; } = 0;

        /// <summary>
        /// @ICMSTot_qBCMonoRet - Valor total da quantidade tributada do ICMS monofásico retido anteriormente [W06d.1]
        /// </summary>
        public double qBCMonoRet { get; set; } = 0;

        /// <summary>
        /// @ICMSTot_vICMSMonoRet - Valor do ICMS monofásico retido anteriormente [W06e]
        /// </summary>
        public double vICMSMonoRet { get; set; } = 0;

        /// <summary>
        /// @ICMSTot_vProd - Valor total dos produtos e serviços [W07]
        /// </summary>
        public double vProd { get; set; } = 0;

        /// <summary>
        /// @ICMSTot_vFrete - Valor total do frete [W08]
        /// </summary>
        public double vFrete { get; set; } = 0;

        /// <summary>
        /// @ICMSTot_vSeg - Valor total do seguro [W09]
        /// </summary>
        public double vSeg { get; set; } = 0;

        /// <summary>
        /// @ICMSTot_vDesc - Valor total do desconto [W10]
        /// </summary>
        public double vDesc { get; set; } = 0;

        /// <summary>
        /// @ICMSTot_vII - Valor total do II (Imposto de Importação) [W11]
        /// </summary>
        public double vII { get; set; } = 0;

        /// <summary>
        /// @ICMSTot_vIPI - Valor total do IPI [W12]
        /// </summary>
        public double vIPI { get; set; } = 0;

        /// <summary>
        /// @ICMSTot_vIPIDevol - Valor total do IPI devolvido. Deve ser informado quando preenchido o Grupo Tributos Devolvidos na emissão de nota finNFe=4 (devolução) nas operações com não contribuintes do IPI. Corresponde ao total da soma dos campos id: UA04. [W12a]
        /// </summary>
        public double vIPIDevol { get; set; } = 0;

        /// <summary>
        /// @ICMSTot_vPIS - Valor total do PIS [W13]
        /// </summary>
        public double vPIS { get; set; } = 0;

        /// <summary>
        /// @ICMSTot_vCOFINS - Valor total do COFINS [W14]
        /// </summary>
        public double vCOFINS { get; set; } = 0;

        /// <summary>
        /// @ICMSTot_vOutro - Outras Despesas acessórias [W15]
        /// </summary>
        public double vOutro { get; set; } = 0;

        /// <summary>
        /// @ICMSTot_vNF - Valor total da NF-e [W16]
        /// </summary>
        public double vNF { get; set; } = 0;

        /// <summary>
        /// @ICMSTot_vTotTrib - Valor estimado total de impostos federais, estaduais e municipais [W16a]
        /// </summary>
        public double vTotTrib { get; set; } = 0;
    }

    /// <summary>
    /// Totais referentes ao ISSQN (Imposto Sobre Serviço de Qualquer Natureza)
    /// </summary>
    [ComVisible(true)]
    [ClassInterface(ClassInterfaceType.AutoDual)]
    [AutoGuid]
    public class ISSQNtot
    {
        /// <summary>
        /// @ISSQNtot_vServ - Valor total dos serviços sob não-incidência ou não tributados pelo ICMS [W18]
        /// </summary>
        public double vServ { get; set; } = 0;

        /// <summary>
        /// @ISSQNtot_vBC - Base de cálculo do ISS [W19]
        /// </summary>
        public double vBC { get; set; } = 0;

        /// <summary>
        /// @ISSQNtot_vISS - Valor total do ISS [W20]
        /// </summary>
        public double vISS { get; set; } = 0;

        /// <summary>
        /// @ISSQNtot_vPIS - Valor do PIS sobre serviços [W21]
        /// </summary>
        public double vPIS { get; set; } = 0;

        /// <summary>
        /// @ISSQNtot_vCOFINS - Valor do COFINS sobre serviços [W22]
        /// </summary>
        public double vCOFINS { get; set; } = 0;

        /// <summary>
        /// @ISSQNtot_dCompet - Data da prestação do serviço (AAAA-MM-DD) [W22a]
        /// </summary>
        public string dCompet { get; set; } = "";

        /// <summary>
        /// @ISSQNtot_vDeducao - Valor dedução para redução da base de cálculo [W22b]
        /// </summary>
        public double vDeducao { get; set; } = 0;

        /// <summary>
        /// @ISSQNtot_vOutro - Valor outras retenções [W22c]
        /// </summary>
        public double vOutro { get; set; } = 0;

        /// <summary>
        /// @ISSQNtot_vDescIncond - Valor desconto incondicionado [W22d]
        /// </summary>
        public double vDescIncond { get; set; } = 0;

        /// <summary>
        /// @ISSQNtot_vDescCond - Valor desconto condicionado [UW22e10]
        /// </summary>
        public double vDescCond { get; set; } = 0;

        /// <summary>
        /// @ISSQNtot_vISSRet - Valor total da retenção de ISS [W22f]
        /// </summary>
        public double vISSRet { get; set; } = 0;

        /// <summary>
        /// @ISSQNtot_cRegTrib - Código do regime especial de tributação [W22g]
        /// </summary>
        public int cRegTrib { get; set; } = 0;
    }

    /// <summary>
    /// Totais referentes ao IBS e CBS
    /// </summary>
    [ComVisible(true)]
    [ClassInterface(ClassInterfaceType.AutoDual)]
    [AutoGuid]
    public class IBSCBSTot
    {
        /// <summary>
        /// @IBSCBSTot_vBCIBSCBS - Valor total da BC do IBS e da CBS - vBCIBSCBS [W35]
        /// </summary>
        public double vBCIBSCBS { get; set; } = 0;

        #region  Grupo total do IBS - gIBS [W36]
        #region Grupo total do IBS da UF - gIBSUF [W37]        
        /// <summary>
        /// @IBSCBSTot_gIBS_gIBSUF_vDif - Valor total do diferimento - vDif [W38]
        /// </summary>
        public double gIBS_gIBSUF_vDif { get; set; } = 0;

        /// <summary>
        /// @IBSCBSTot_gIBS_gIBSUF_vDevTrib - Valor total de devolução de tributos - vDevTrib [W39]
        /// </summary>
        public double gIBS_gIBSUF_vDevTrib { get; set; } = 0;

        /// <summary>
        /// @IBSCBSTot_gIBS_gIBSUF_vIBSUF - Valor total do IBS da UF - vIBSUF [W41]
        /// </summary>
        public double gIBS_gIBSUF_vIBSUF { get; set; } = 0;
        #endregion

        #region Grupo total do IBS do Município - gIBSMun [W42]
        /// <summary>
        /// @IBSCBSTot_gIBS_gIBSMun_vDif - Valor total do diferimento - vDif [W43]
        /// </summary>
        public double gIBS_gIBSMun_vDif { get; set; } = 0;

        /// <summary>
        /// @IBSCBSTot_gIBS_gIBSMun_vDevTrib - Valor total de devolução de tributos - vDevTrib [W44]
        /// </summary>
        public double gIBS_gIBSMun_vDevTrib { get; set; } = 0;

        /// <summary>
        /// @IBSCBSTot_gIBS_gIBSMun_vIBSMun - Valor total do IBS do Município - vIBSMun [W46]
        /// </summary>
        public double gIBS_gIBSMun_vIBSMun { get; set; } = 0;
        #endregion

        /// <summary>
        /// @IBSCBSTot_gIBS_vIBS - Valor total do IBS - vIBS[W47]
        /// </summary>
        public double gIBS_vIBS { get; set; } = 0;

        /// <summary>
        /// @IBSCBSTot_gIBS_vCredPres - Valor total do crédito presumido - vCredPres [W48]
        /// </summary>
        public double gIBS_vCredPres { get; set; } = 0;

        /// <summary>
        /// @IBSCBSTot_gIBS_vCredPresCondSus - Valor total do crédito presumido em condição suspensiva - vCredPresCondSus [W49]
        /// </summary>
        public double gIBS_vCredPresCondSus { get; set; } = 0;
        #endregion

        #region Grupo total da CBS - gCBS [W50]
        /// <summary>
        /// @IBSCBSTot_gCBS_vDif - Valor total do diferimento - vDif [W53]
        /// </summary>
        public double gCBS_vDif { get; set; } = 0;

        /// <summary>
        /// @IBSCBSTot_gCBS_vDevTrib - Valor total de devolução de tributos - vDevTrib [W54]
        /// </summary>
        public double gCBS_vDevTrib { get; set; } = 0;

        /// <summary>
        /// @IBSCBSTot_gCBS_vCBS - Valor total da CBS - vCBS [W56]
        /// </summary>
        public double gCBS_vCBS { get; set; } = 0;

        /// <summary>
        /// @IBSCBSTot_gCBS_vCredPres - Valor total do crédito presumido - vCredPres [W56a]
        /// </summary>
        public double gCBS_vCredPres { get; set; } = 0;

        /// <summary>
        /// @IBSCBSTot_gCBS_vCredPresCondSus - Valor total do crédito presumido em condição suspensiva - vCredPresCondSus [W56b]
        /// </summary>
        public double gCBS_vCredPresCondSus { get; set; } = 0;
        #endregion

        #region Grupo total da Monofasia - gMono [W57]
        /// <summary>
        /// @IBSCBSTot_gMono_vIBSMono - Valor total do IBS monofásico - vIBSMono [W58]
        /// </summary>
        public double gMono_vIBSMono { get; set; } = 0;

        /// <summary>
        /// @IBSCBSTot_gMono_vCBSMono - Valor total da CBS monofásica - vCBSMono [W59]
        /// </summary>
        public double gMono_vCBSMono { get; set; } = 0;

        /// <summary>
        /// @IBSCBSTot_gMono_vIBSMonoReten - Valor total do IBS monofásico sujeito a retenção - vIBSMonoReten [W59a]
        /// </summary>
        public double gMono_vIBSMonoReten { get; set; } = 0;

        /// <summary>
        /// @IBSCBSTot_gMono_vCBSMonoReten - Valor total da CBS monofásica sujeita a retenção - vCBSMonoReten [W59b]
        /// </summary>
        public double gMono_vCBSMonoReten { get; set; } = 0;

        /// <summary>
        /// @IBSCBSTot_gMono_vIBSMonoRet - Valor total do IBS monofásico retido anteriormente - vIBSMonoRet [W59c]
        /// </summary>
        public double gMono_vIBSMonoRet { get; set; } = 0;

        /// <summary>
        /// @IBSCBSTot_gMono_vCBSMonoRet - Valor total da CBS monofásica retida anteriormente - vCBSMonoRet [W59d]
        /// </summary>
        public double gMono_vCBSMonoRet { get; set; } = 0;
        #endregion

        #region Grupo total do Estorno de Crédito - gEstornoCred - [W59e]
        /// <summary>
        /// @IBSCBSTot_gEstornoCred_vIBSEstCred - Valor total do IBS estornado - vIBSEstCred [W59f]
        /// </summary>
        public double gEstornoCred_vIBSEstCred { get; set; } = 0;

        /// <summary>
        /// @IBSCBSTot_gEstornoCred_vCBSEstCred - Valor total da CBS estornada - vCBSEstCred [W59g]
        /// </summary>
        public double gEstornoCred_vCBSEstCred { get; set; } = 0;
        #endregion
    }

    [ComVisible(true)]
    [ClassInterface(ClassInterfaceType.AutoDual)]
    [AutoGuid]
    public class ItemFiscalVM
    {
        /// <summary>
        /// Número sequencial do item fiscal
        /// </summary>
        [JsonProperty(Order = 1)]
        public int Item { get; set; }

        [JsonProperty(Order = 3)]
        public ImpostoVM Imposto { get; set; } = new ImpostoVM();

        [JsonProperty(Order = 4)]
        public ImpostoDevolVM impostoDevol { get; set; } = new ImpostoDevolVM();

        /// <summary>
        /// Informações adicionais do produto (norma referenciada, informações complementares, etc)
        /// </summary>
        [JsonProperty(Order = 5)]
        public string infAdProd { get; set; }

        [ComVisible(true)]
        [ClassInterface(ClassInterfaceType.AutoDual)]
        [AutoGuid]
        public class ImpostoVM
        {
            public VariaveisFiscaisVM VariaveisFiscais { get; set; } = new VariaveisFiscaisVM();
        }

        [ComVisible(true)]
        [ClassInterface(ClassInterfaceType.AutoDual)]
        [AutoGuid]
        public class ImpostoDevolVM
        {
            /// <summary>
            /// Percentual de mercadoria devolvida [UA02]
            /// </summary>
            public string pDevol { get; set; }

            /// <summary>
            /// Informação de IPI devolvido
            /// </summary>
            public IPIDevolVM IPI { get; set; } = new IPIDevolVM();

            /// <summary>
            /// Informação de IPI devolvido
            /// </summary>
            [ComVisible(true)]
            [ClassInterface(ClassInterfaceType.AutoDual)]
            [AutoGuid]
            public class IPIDevolVM
            {
                /// <summary>
                /// Valor do IPI devolvido [UA04]
                /// </summary>
                public string vIPIDevol { get; set; }
            }
        }
    }
}