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
        /// @ICMSTot_vBC - Base de cálculo do ICMS
        /// </summary>
        public double vBC { get; set; } = 0;

        /// <summary>
        /// @ICMSTot_vICMS - Valor total do ICMS
        /// </summary>
        public double vICMS { get; set; } = 0;

        /// <summary>
        /// @ICMSTot_vICMSDeson - Valor total do ICMS desonerado
        /// </summary>
        public double vICMSDeson { get; set; } = 0;

        /// <summary>
        /// @ICMSTot_vFCPUFDest - Valor total do ICMS relativo ao Fundo de Combate à Pobreza (FCP) para a UF de destino
        /// </summary>
        public double vFCPUFDest { get; set; }

        /// <summary>
        /// @ICMSTot_vICMSUFDest - Valor total do ICMS de partilha para a UF do destinatário
        /// </summary>
        public double vICMSUFDest { get; set; }

        /// <summary>
        /// @ICMSTot_vICMSUFRemet - Valor total do ICMS de partilha para a UF do remetente
        /// </summary>
        public double vICMSUFRemet { get; set; }

        /// <summary>
        /// @ICMSTot_vFCP - Valor total do FCP (Fundo de Combate à Pobreza)
        /// </summary>
        public double vFCP { get; set; } = 0;

        /// <summary>
        /// @ICMSTot_vBCST - Base de cálculo do ICMS de Substituição Tributária
        /// </summary>
        public double vBCST { get; set; } = 0;

        /// <summary>
        /// @ICMSTot_vST - Valor total do ICMS de Substituição Tributária
        /// </summary>
        public double vST { get; set; } = 0;

        /// <summary>
        /// @ICMSTot_vFCPST - Valor total do FCP (Fundo de Combate à Pobreza) retido por substituição tributária
        /// </summary>
        public double vFCPST { get; set; } = 0;

        /// <summary>
        /// @ICMSTot_vFCPSTRet - Valor total do FCP (Fundo de Combate à Pobreza) retido anteriormente por substituição tributária
        /// </summary>
        public double vFCPSTRet { get; set; } = 0;

        /// <summary>
        /// @ICMSTot_qBCMono - Valor total da quantidade tributada do ICMS monofásico próprio
        /// </summary>
        public double qBCMono { get; set; } = 0;

        /// <summary>
        /// @ICMSTot_vICMSMono - Valor total do ICMS monofásico próprio
        /// </summary>
        public double vICMSMono { get; set; } = 0;

        /// <summary>
        /// @ICMSTot_qBCMonoReten - Valor total da quantidade tributada do ICMS monofásico sujeito a retenção
        /// </summary>
        public double qBCMonoReten { get; set; } = 0;

        /// <summary>
        /// @ICMSTot_vICMSMonoReten - Valor total do ICMS monofásico sujeito a retenção
        /// </summary>
        public double vICMSMonoReten { get; set; } = 0;

        /// <summary>
        /// @ICMSTot_qBCMonoRet - Valor total da quantidade tributada do ICMS monofásico retido anteriormente
        /// </summary>
        public double qBCMonoRet { get; set; } = 0;

        /// <summary>
        /// @ICMSTot_vICMSMonoRet - Valor do ICMS monofásico retido anteriormente
        /// </summary>
        public double vICMSMonoRet { get; set; } = 0;

        /// <summary>
        /// @ICMSTot_vProd - Valor total dos produtos e serviços
        /// </summary>
        public double vProd { get; set; } = 0;

        /// <summary>
        /// @ICMSTot_vFrete - Valor total do frete
        /// </summary>
        public double vFrete { get; set; } = 0;

        /// <summary>
        /// @ICMSTot_vSeg - Valor total do seguro
        /// </summary>
        public double vSeg { get; set; } = 0;

        /// <summary>
        /// @ICMSTot_vDesc - Valor total do desconto
        /// </summary>
        public double vDesc { get; set; } = 0;

        /// <summary>
        /// @ICMSTot_vII - Valor total do II (Imposto de Importação)
        /// </summary>
        public double vII { get; set; } = 0;

        /// <summary>
        /// @ICMSTot_vIPI - Valor total do IPI
        /// </summary>
        public double vIPI { get; set; } = 0;

        /// <summary>
        /// @ICMSTot_vIPIDevol - Valor total do IPI devolvido. Deve ser informado quando preenchido o Grupo Tributos Devolvidos na emissão de nota finNFe=4 (devolução) nas operações com não contribuintes do IPI. Corresponde ao total da soma dos campos id: UA04.
        /// </summary>
        public double vIPIDevol { get; set; } = 0;

        /// <summary>
        /// @ICMSTot_vPIS - Valor total do PIS
        /// </summary>
        public double vPIS { get; set; } = 0;

        /// <summary>
        /// @ICMSTot_vCOFINS - Valor total do COFINS
        /// </summary>
        public double vCOFINS { get; set; } = 0;

        /// <summary>
        /// @ICMSTot_vOutro - Outras Despesas acessórias
        /// </summary>
        public double vOutro { get; set; } = 0;

        /// <summary>
        /// @ICMSTot_vNF - Valor total da NF-e
        /// </summary>
        public double vNF { get; set; } = 0;

        /// <summary>
        /// @ICMSTot_vTotTrib - Valor estimado total de impostos federais, estaduais e municipais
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
        /// @ISSQNtot_vServ - Valor total dos serviços sob não-incidência ou não tributados pelo ICMS
        /// </summary>
        public double vServ { get; set; } = 0;

        /// <summary>
        /// @ISSQNtot_vBC - Base de cálculo do ISS
        /// </summary>
        public double vBC { get; set; } = 0;

        /// <summary>
        /// @ISSQNtot_vISS - Valor total do ISS
        /// </summary>
        public double vISS { get; set; } = 0;

        /// <summary>
        /// @ISSQNtot_vPIS - Valor do PIS sobre serviços
        /// </summary>
        public double vPIS { get; set; } = 0;

        /// <summary>
        /// @ISSQNtot_vCOFINS - Valor do COFINS sobre serviços
        /// </summary>
        public double vCOFINS { get; set; } = 0;

        /// <summary>
        /// @ISSQNtot_dCompet - Data da prestação do serviço (AAAA-MM-DD)
        /// </summary>
        public string dCompet { get; set; } = "";

        /// <summary>
        /// @ISSQNtot_vDeducao - Valor dedução para redução da base de cálculo
        /// </summary>
        public double vDeducao { get; set; } = 0;

        /// <summary>
        /// @ISSQNtot_vOutro - Valor outras retenções
        /// </summary>
        public double vOutro { get; set; } = 0;

        /// <summary>
        /// @ISSQNtot_vDescIncond - Valor desconto incondicionado
        /// </summary>
        public double vDescIncond { get; set; } = 0;

        /// <summary>
        /// @ISSQNtot_vDescCond - Valor desconto condicionado
        /// </summary>
        public double vDescCond { get; set; } = 0;

        /// <summary>
        /// @ISSQNtot_vISSRet - Valor total da retenção de ISS
        /// </summary>
        public double vISSRet { get; set; } = 0;

        /// <summary>
        /// @ISSQNtot_cRegTrib - Código do regime especial de tributação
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
        /// @IBSCBSTot_vBCIBSCBS - Valor total da BC do IBS e da CBS [tag W35]
        /// </summary>
        public double vBC { get; set; } = 0;

        /// <summary>
        /// @IBSCBSTot_vIBS - Valor total do IBS [tag W47]
        /// </summary>
        public double vIBS { get; set; } = 0;

        /// <summary>
        /// @IBSCBSTot_vCBS - Valor total da CBS [tag W56]
        /// </summary>
        public double vCBS { get; set; } = 0;

        /// <summary>
        /// @IBSCBSTot_vIS - Valor total do Imposto Seletivo [tag W33]
        /// </summary>
        public double vIS { get; set; } = 0;

        /// <summary>
        /// @IBSCBSTot_vIBSMono - Valor total do IBS monofásico [tag W58]
        /// </summary>
        public double vIBSMono { get; set; } = 0;

        /// <summary>
        /// @IBSCBSTot_vCBSMono - Valor total da CBS monofásica [tag W59]
        /// </summary>
        public double vCBSMono { get; set; } = 0;

        /// <summary>
        /// @IBSCBSTot_vIBSMonoReten - Valor total do IBS monofásico sujeito a retenção [tag W59a]
        /// </summary>
        public double vIBSMonoReten { get; set; } = 0;

        /// <summary>
        /// @IBSCBSTot_vCBSMonoReten - Valor total da CBS monofásica sujeita a retenção [tag W59b]
        /// </summary>
        public double vCBSMonoReten { get; set; } = 0;

        /// <summary>
        /// @IBSCBSTot_vIBSMonoRet - Valor total do IBS monofásico retido anteriormente [tag W59c]
        /// </summary>
        public double vIBSMonoRet { get; set; } = 0;

        /// <summary>
        /// @IBSCBSTot_vCBSMonoRet - Valor total da CBS monofásica retida anteriormente [tag W59d]
        /// </summary>
        public double vCBSMonoRet { get; set; } = 0;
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
            /// Percentual de mercadoria devolvida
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
                /// Valor do IPI devolvido
                /// </summary>
                public string vIPIDevol { get; set; }
            }
        }
    }
}