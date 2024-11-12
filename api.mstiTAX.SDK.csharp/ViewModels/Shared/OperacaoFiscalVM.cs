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
        public OperacaoFiscalVM()
        {
            Itens = new ItemFiscalVM[0];            
        }

        /// <summary>
        /// Informações fiscais dos produtos e serviços
        /// </summary>
        [JsonProperty(Order = 1)]
        public ItemFiscalVM[] Itens { get; set; }

        /// <summary>
        /// Totalizadores da operação fiscal
        /// </summary>
        [JsonProperty(Order = 2)]
        public Total Total { get; set; } = new Total();

        /// <summary>
        /// Informações adicionais da NF-e
        /// </summary>
        [JsonProperty(Order = 3)]
        public dynamic infAdic { get; set; }
    }

    [ComVisible(true)]
    [ClassInterface(ClassInterfaceType.AutoDual)]
    [AutoGuid]
    public class Total
    {
        public ICMSTot ICMSTot { get; set; } = new ICMSTot();

        public ISSQNtot ISSQNtot { get; set; } = new ISSQNtot();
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
        public decimal vBC { get; set; } = 0;

        /// <summary>
        /// @ICMSTot_vICMS - Valor total do ICMS
        /// </summary>
        public decimal vICMS { get; set; } = 0;

        /// <summary>
        /// @ICMSTot_vICMSDeson - Valor total do ICMS desonerado
        /// </summary>
        public decimal vICMSDeson { get; set; } = 0;

        /// <summary>
        /// @ICMSTot_vFCPUFDest - Valor total do ICMS relativo ao Fundo de Combate à Pobreza (FCP) para a UF de destino
        /// </summary>
        public decimal vFCPUFDest { get; set; }

        /// <summary>
        /// @ICMSTot_vICMSUFDest - Valor total do ICMS de partilha para a UF do destinatário
        /// </summary>
        public decimal vICMSUFDest { get; set; }

        /// <summary>
        /// @ICMSTot_vICMSUFRemet - Valor total do ICMS de partilha para a UF do remetente
        /// </summary>
        public decimal vICMSUFRemet { get; set; }

        /// <summary>
        /// @ICMSTot_vFCP - Valor total do FCP (Fundo de Combate à Pobreza)
        /// </summary>
        public decimal vFCP { get; set; } = 0;

        /// <summary>
        /// @ICMSTot_vBCST - Base de cálculo do ICMS de Substituição Tributária
        /// </summary>
        public decimal vBCST { get; set; } = 0;

        /// <summary>
        /// @ICMSTot_vST - Valor total do ICMS de Substituição Tributária
        /// </summary>
        public decimal vST { get; set; } = 0;

        /// <summary>
        /// @ICMSTot_vFCPST - Valor total do FCP (Fundo de Combate à Pobreza) retido por substituição tributária
        /// </summary>
        public decimal vFCPST { get; set; } = 0;

        /// <summary>
        /// @ICMSTot_vFCPSTRet - Valor total do FCP (Fundo de Combate à Pobreza) retido anteriormente por substituição tributária
        /// </summary>
        public decimal vFCPSTRet { get; set; } = 0;

        /// <summary>
        /// @ICMSTot_qBCMono - Valor total da quantidade tributada do ICMS monofásico próprio
        /// </summary>
        public decimal qBCMono { get; set; } = 0;

        /// <summary>
        /// @ICMSTot_vICMSMono - Valor total do ICMS monofásico próprio
        /// </summary>
        public decimal vICMSMono { get; set; } = 0;

        /// <summary>
        /// @ICMSTot_qBCMonoReten - Valor total da quantidade tributada do ICMS monofásico sujeito a retenção
        /// </summary>
        public decimal qBCMonoReten { get; set; } = 0;

        /// <summary>
        /// @ICMSTot_vICMSMonoReten - Valor total do ICMS monofásico sujeito a retenção
        /// </summary>
        public decimal vICMSMonoReten { get; set; } = 0;

        /// <summary>
        /// @ICMSTot_qBCMonoRet - Valor total da quantidade tributada do ICMS monofásico retido anteriormente
        /// </summary>
        public decimal qBCMonoRet { get; set; } = 0;

        /// <summary>
        /// @ICMSTot_vICMSMonoRet - Valor do ICMS monofásico retido anteriormente
        /// </summary>
        public decimal vICMSMonoRet { get; set; } = 0;

        /// <summary>
        /// @ICMSTot_vProd - Valor total dos produtos e serviços
        /// </summary>
        public decimal vProd { get; set; } = 0;

        /// <summary>
        /// @ICMSTot_vFrete - Valor total do frete
        /// </summary>
        public decimal vFrete { get; set; } = 0;

        /// <summary>
        /// @ICMSTot_vSeg - Valor total do seguro
        /// </summary>
        public decimal vSeg { get; set; } = 0;

        /// <summary>
        /// @ICMSTot_vDesc - Valor total do desconto
        /// </summary>
        public decimal vDesc { get; set; } = 0;

        /// <summary>
        /// @ICMSTot_vII - Valor total do II (Imposto de Importação)
        /// </summary>
        public decimal vII { get; set; } = 0;

        /// <summary>
        /// @ICMSTot_vIPI - Valor total do IPI
        /// </summary>
        public decimal vIPI { get; set; } = 0;

        /// <summary>
        /// @ICMSTot_vIPIDevol - Valor total do IPI devolvido. Deve ser informado quando preenchido o Grupo Tributos Devolvidos na emissão de nota finNFe=4 (devolução) nas operações com não contribuintes do IPI. Corresponde ao total da soma dos campos id: UA04.
        /// </summary>
        public decimal vIPIDevol { get; set; } = 0;

        /// <summary>
        /// @ICMSTot_vPIS - Valor total do PIS
        /// </summary>
        public decimal vPIS { get; set; } = 0;

        /// <summary>
        /// @ICMSTot_vCOFINS - Valor total do COFINS
        /// </summary>
        public decimal vCOFINS { get; set; } = 0;

        /// <summary>
        /// @ICMSTot_vOutro - Outras Despesas acessórias
        /// </summary>
        public decimal vOutro { get; set; } = 0;

        /// <summary>
        /// @ICMSTot_vNF - Valor total da NF-e
        /// </summary>
        public decimal vNF { get; set; } = 0;

        /// <summary>
        /// @ICMSTot_vTotTrib - Valor estimado total de impostos federais, estaduais e municipais
        /// </summary>
        public decimal vTotTrib { get; set; } = 0;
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
        public decimal vServ { get; set; } = 0;

        /// <summary>
        /// @ISSQNtot_vBC - Base de cálculo do ISS
        /// </summary>
        public decimal vBC { get; set; } = 0;

        /// <summary>
        /// @ISSQNtot_vISS - Valor total do ISS
        /// </summary>
        public decimal vISS { get; set; } = 0;

        /// <summary>
        /// @ISSQNtot_vPIS - Valor do PIS sobre serviços
        /// </summary>
        public decimal vPIS { get; set; } = 0;

        /// <summary>
        /// @ISSQNtot_vCOFINS - Valor do COFINS sobre serviços
        /// </summary>
        public decimal vCOFINS { get; set; } = 0;

        /// <summary>
        /// @ISSQNtot_dCompet - Data da prestação do serviço (AAAA-MM-DD)
        /// </summary>
        public string dCompet { get; set; } = "";

        /// <summary>
        /// @ISSQNtot_vDeducao - Valor dedução para redução da base de cálculo
        /// </summary>
        public decimal vDeducao { get; set; } = 0;

        /// <summary>
        /// @ISSQNtot_vOutro - Valor outras retenções
        /// </summary>
        public decimal vOutro { get; set; } = 0;

        /// <summary>
        /// @ISSQNtot_vDescIncond - Valor desconto incondicionado
        /// </summary>
        public decimal vDescIncond { get; set; } = 0;

        /// <summary>
        /// @ISSQNtot_vDescCond - Valor desconto condicionado
        /// </summary>
        public decimal vDescCond { get; set; } = 0;

        /// <summary>
        /// @ISSQNtot_vISSRet - Valor total da retenção de ISS
        /// </summary>
        public decimal vISSRet { get; set; } = 0;

        /// <summary>
        /// @ISSQNtot_cRegTrib - Código do regime especial de tributação
        /// </summary>
        public int cRegTrib { get; set; } = 0;
    }

    [ComVisible(true)]
    [ClassInterface(ClassInterfaceType.AutoDual)]
    [AutoGuid]
    public class ItemFiscalVM
    {
        public ItemFiscalVM()
        {
            Imposto = new ImpostoVM();
            impostoDevol = new ImpostoDevolVM();
        }

        /// <summary>
        /// Número sequencial do item fiscal
        /// </summary>
        [JsonProperty(Order = 1)]
        public int Item { get; set; }

        [JsonProperty(Order = 3)]
        public ImpostoVM Imposto { get; set; }

        [JsonProperty(Order = 4)]
        public ImpostoDevolVM impostoDevol { get; set; }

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
            public ImpostoVM()
            {
                VariaveisFiscais = new VariaveisFiscaisVM();
            }

            public VariaveisFiscaisVM VariaveisFiscais { get; set; }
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
            public IPIDevolVM IPI { get; set; }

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