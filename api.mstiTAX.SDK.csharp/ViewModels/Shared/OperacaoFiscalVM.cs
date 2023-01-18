using Newtonsoft.Json;

namespace api.mstiTAX.SDK.csharp.ViewModels.Shared
{
    /// <summary>
    /// Operação fiscal que originará a nota fiscal
    /// </summary>
    public class OperacaoFiscalVM
    {
        public OperacaoFiscalVM()
        {
            Itens = new List<ItemFiscalVM>();
        }

        /// <summary>
        /// Informações fiscais dos produtos e serviços
        /// </summary>
        [JsonProperty(Order = 1)]
        public ICollection<ItemFiscalVM> Itens { get; set; }

        /// <summary>
        /// Totalizadores da operação fiscal
        /// </summary>
        [JsonProperty(Order = 2)]
        public Total Total { get; set; }

        /// <summary>
        /// Informações adicionais da NF-e
        /// </summary>
        [JsonProperty(Order = 3)]
        public dynamic infAdic { get; set; }
    }

    public class Total
    {
        public ICMSTot ICMSTot { get; set; } = new ICMSTot();

        public ISSQNtot ISSQNtot { get; set; } = new ISSQNtot();
    }

    /// <summary>
    /// Totais referentes ao ICMS
    /// </summary>
    public class ICMSTot
    {
        /// <summary>
        /// Base de cálculo do ICMS
        /// </summary>
        public decimal vBC { get; set; } = 0;

        /// <summary>
        /// Valor total do ICMS
        /// </summary>
        public decimal vICMS { get; set; } = 0;

        /// <summary>
        /// Valor total do ICMS desonerado
        /// </summary>
        public decimal vICMSDeson { get; set; } = 0;

        /// <summary>
        /// Valor total do ICMS relativo ao Fundo de Combate à Pobreza (FCP) para a UF de destino
        /// </summary>
        public decimal vFCPUFDest { get; set; }

        /// <summary>
        /// Valor total do ICMS de partilha para a UF do destinatário
        /// </summary>
        public decimal vICMSUFDest { get; set; }

        /// <summary>
        /// Valor total do ICMS de partilha para a UF do remetente
        /// </summary>
        public decimal vICMSUFRemet { get; set; }

        /// <summary>
        /// Valor total do FCP (Fundo de Combate à Pobreza)
        /// </summary>
        public decimal vFCP { get; set; } = 0;

        /// <summary>
        /// Base de cálculo do ICMS de Substituição Tributária
        /// </summary>
        public decimal vBCST { get; set; } = 0;

        /// <summary>
        /// Valor total do ICMS de Substituição Tributária
        /// </summary>
        public decimal vST { get; set; } = 0;

        /// <summary>
        /// Valor total do FCP (Fundo de Combate à Pobreza) retido por substituição tributária
        /// </summary>
        public decimal vFCPST { get; set; } = 0;

        /// <summary>
        /// Valor total do FCP (Fundo de Combate à Pobreza) retido anteriormente por substituição tributária
        /// </summary>
        public decimal vFCPSTRet { get; set; } = 0;

        /// <summary>
        /// Valor total dos produtos e serviços
        /// </summary>
        public decimal vProd { get; set; } = 0;

        /// <summary>
        /// Valor total do frete
        /// </summary>
        public decimal vFrete { get; set; } = 0;

        /// <summary>
        /// Valor total do seguro
        /// </summary>
        public decimal vSeg { get; set; } = 0;

        /// <summary>
        /// Valor total do desconto
        /// </summary>
        public decimal vDesc { get; set; } = 0;

        /// <summary>
        /// Valor total do II (Imposto de Importação)
        /// </summary>
        public decimal vII { get; set; } = 0;

        /// <summary>
        /// Valor total do IPI
        /// </summary>
        public decimal vIPI { get; set; } = 0;

        /// <summary>
        /// Valor total do IPI devolvido. Deve ser informado quando preenchido o Grupo Tributos Devolvidos na emissão de nota finNFe=4 (devolução) nas operações com não contribuintes do IPI. Corresponde ao total da soma dos campos id: UA04.
        /// </summary>
        public decimal vIPIDevol { get; set; } = 0;

        /// <summary>
        /// Valor total do PIS
        /// </summary>
        public decimal vPIS { get; set; } = 0;

        /// <summary>
        /// Valor total do COFINS
        /// </summary>
        public decimal vCOFINS { get; set; } = 0;

        /// <summary>
        /// Outras Despesas acessórias
        /// </summary>
        public decimal vOutro { get; set; } = 0;

        /// <summary>
        /// Valor total da NF-e
        /// </summary>
        public decimal vNF { get; set; } = 0;

        /// <summary>
        /// Valor estimado total de impostos federais, estaduais e municipais
        /// </summary>
        public decimal vTotTrib { get; set; } = 0;
    }

    /// <summary>
    /// Totais referentes ao ISSQN (Imposto Sobre Serviço de Qualquer Natureza)
    /// </summary>
    public class ISSQNtot
    {
        /// <summary>
        /// Valor total dos serviços sob não-incidência ou não tributados pelo ICMS
        /// </summary>
        public decimal vServ { get; set; } = 0;

        /// <summary>
        /// Base de cálculo do ISS
        /// </summary>
        public decimal vBC { get; set; } = 0;

        /// <summary>
        /// Valor total do ISS
        /// </summary>
        public decimal vISS { get; set; } = 0;

        /// <summary>
        /// Valor do PIS sobre serviços
        /// </summary>
        public decimal vPIS { get; set; } = 0;

        /// <summary>
        /// Valor do COFINS sobre serviços
        /// </summary>
        public decimal vCOFINS { get; set; } = 0;

        /// <summary>
        /// Data da prestação do serviço (AAAA-MM-DD)
        /// </summary>
        public string dCompet { get; set; } = "";

        /// <summary>
        /// Valor dedução para redução da base de cálculo
        /// </summary>
        public decimal vDeducao { get; set; } = 0;

        /// <summary>
        /// Valor outras retenções
        /// </summary>
        public decimal vOutro { get; set; } = 0;

        /// <summary>
        /// Valor desconto incondicionado
        /// </summary>
        public decimal vDescIncond { get; set; } = 0;

        /// <summary>
        /// Valor desconto condicionado
        /// </summary>
        public decimal vDescCond { get; set; } = 0;

        /// <summary>
        /// Valor total da retenção de ISS
        /// </summary>
        public decimal vISSRet { get; set; } = 0;

        /// <summary>
        /// Código do regime especial de tributação
        /// </summary>
        public int cRegTrib { get; set; } = 0;
    }

    public struct ItemFiscalVM
    {
        /// <summary>
        /// Número sequencial do item fiscal
        /// </summary>
        [JsonProperty(Order = 1)]
        public int Item { get; set; }

        /// <summary> 
        /// Informações cadastrais do produto 
        /// <para></para> 
        /// <para>Tipo dinâmico. Podem ser criadas regras para criação de qualquer campos apartir do campo "Prod"</para> 
        /// <para></para> 
        /// <para>Exemplos:</para> 
        /// <para>Prod.CFOP</para> 
        /// <para>Prod.CEST</para> 
        /// </summary> 
        [JsonProperty(Order = 2)]
        public dynamic Prod { get; set; }

        [JsonProperty(Order = 3)]
        public ImpostoVM Imposto { get; set; }

        public struct ImpostoVM
        {
            /// <summary> 
            /// Informações do ICMS da Operação própria e ST
            ///             
            /// Tipos de retornos possíveis para emitente do Regime Normal: 
            /// 
            /// <para>ICMS00 - Tributada integralmente</para> 
            /// <para>ICMS10 - Tributada e com cobrança do ICMS por substituição tributária</para> 
            /// <para>ICMS20 - Tributação com redução de base de cálculo</para> 
            /// <para>ICMS30 - Tributação Isenta ou não tributada e com cobrança do ICMS por substituição tributária</para> 
            /// <para>ICMS40 - Tributação Isenta, Não tributada ou Suspensão</para> 
            /// <para>ICMS51 - Tributação com Diferimento (a exigência do preenchimento das informações do ICMS diferido fica a critério de cada UF)</para> 
            /// <para>ICMS60 - Tributação ICMS cobrado anteriormente por substituição tributária</para> 
            /// <para>ICMS70 - Tributação ICMS com redução de base de cálculo e cobrança do ICMS por substituição tributária</para> 
            /// <para>ICMS90 - Tributação ICMS: Outros</para> 
            /// 
            /// Tipos de retornos possíveis para emitente do Simples Nacional: 
            /// 
            /// <para>ICMSSN101 - Tributação ICMS pelo Simples Nacional, CSOSN=101</para> 
            /// <para>ICMSSN102 - Tributação ICMS pelo Simples Nacional, CSOSN=102, 103, 300 ou 400</para> 
            /// <para>ICMSSN201 - Tributação ICMS pelo Simples Nacional, CSOSN=201</para> 
            /// <para>ICMSSN202 - Tributação ICMS pelo Simples Nacional, CSOSN=202 ou 203</para> 
            /// <para>ICMSSN500 - Tributação ICMS pelo Simples Nacional, CSOSN=500</para> 
            /// <para>ICMSSN900 - Tributação ICMS pelo Simples Nacional, CSOSN=900</para>             
            /// </summary> 
            public dynamic ICMS { get; set; }

            /// <summary>
            /// Imposto sobre Produtos Industrializados
            /// </summary>
            public dynamic IPI { get; set; }

            /// <summary>
            /// Grupo Imposto de Importação
            /// </summary>
            public dynamic II { get; set; }

            /// <summary>
            /// Grupo PIS
            /// </summary>
            public dynamic PIS { get; set; }

            /// <summary>
            /// Grupo COFINS
            /// </summary>
            public dynamic COFINS { get; set; }

            /// <summary> 
            /// Informação do ICMS Interestadual 
            /// <para></para> 
            /// <para>Grupo a ser informado nas vendas interestaduais para consumidor final, não contribuinte do ICMS.</para> 
            /// <para></para> 
            /// <para>Observação: Este grupo não deve ser utilizado nas operações com veículos automotores novos efetuadas por meio de faturamento direto para o consumidor (Convênio ICMS 51/00), as quais possuem grupo de campos próprio (ICMSPart)</para> 
            /// </summary> 
            public dynamic ICMSUFDest { get; set; }

            public VariaveisFiscais VariaveisFiscais { get; set; }
        }
    }

    /// <summary>
    /// Variáveis fiscais que podem ser utilizadas para construção de fórmulas ou expressões das regras
    /// </summary>
    public class VariaveisFiscais
    {
        #region Atributos do item fiscal
        /// <summary>
        /// Código Fiscal de Operações e Prestações
        /// </summary>
        [JsonProperty(PropertyName = "@CFOP")]
        public string @CFOP { get; set; } = "";

        /// <summary>
        /// Código Especificador da Substituição Tributária
        /// </summary>
        [JsonProperty(PropertyName = "@CEST")]
        public string @CEST { get; set; } = "";
        #endregion

        #region Variáveis do ICMS
        /// <summary>
        /// Código da Situação Tributária do ICMS
        /// </summary>
        [JsonProperty(PropertyName = "@ICMS_CST")]
        public string @ICMS_CST { get; set; } = "";

        /// <summary> 
        /// Modalidade de determinação da base de cálculo do ICMS
        /// 
        /// <para>0 - Margem Valor Agregado (%);</para> 
        /// <para>1 - Pauta (Valor);</para> 
        /// <para>2 - Preço Tabelado Máx. (valor);</para> 
        /// <para>3 - Valor da operação.</para> 
        /// </summary> 
        [JsonProperty(PropertyName = "@ICMS_modBC")]
        public int @ICMS_modBC { get; set; }

        /// <summary>
        /// Percentual da Redução de base de cálculo do ICMS
        /// </summary>
        [JsonProperty(PropertyName = "@ICMS_pRedBC")]
        public decimal @ICMS_pRedBC { get; set; }

        /// <summary>
        /// Valor do ICMS desonerado
        /// </summary>
        [JsonProperty(PropertyName = "@ICMS_vICMSDeson")]
        public decimal @ICMS_vICMSDeson { get; set; }

        /// <summary> 
        /// Motivo da desoneração do ICMS
        /// 
        /// <para>1 - Táxi;</para> 
        /// <para>3 - Uso na agropecuária / Produtor Agropecuário;</para> 
        /// <para>4 - Frotista/Locadora;</para> 
        /// <para>5 - Diplomático/Consular;</para> 
        /// <para>6 - Utilitários e Motocicletas da Amazônia Ocidental e Áreas de Livre Comércio (Resolução 714/88 e 790/94 – CONTRAN e suas alterações);</para> 
        /// <para>7 - SUFRAMA;</para> 
        /// <para>8 - Venda a Órgão Público;</para> 
        /// <para>9 - Outros;</para> 
        /// <para>10 - Deficiente Condutor (Convênio ICMS 38/12);</para> 
        /// <para>11 - Deficiente Não Condutor (Convênio ICMS 38/12);</para> 
        /// <para>12 - Órgão de fomento e desenvolvimento agropecuário.</para> 
        /// </summary> 
        [JsonProperty(PropertyName = "@ICMS_motDesICMS")]
        public int @ICMS_motDesICMS { get; set; }

        /// <summary>
        /// Valor da base de cálculo do ICMS
        /// </summary>
        [JsonProperty(PropertyName = "@ICMS_vBC")]
        public decimal @ICMS_vBC { get; set; }

        /// <summary>
        /// Alíquota do ICMS
        /// </summary>
        [JsonProperty(PropertyName = "@ICMS_pICMS")]
        public decimal @ICMS_pICMS { get; set; }

        /// <summary>
        /// Valor do ICMS da Operação (Valor como se não tivesse o diferimento)
        /// </summary>
        [JsonProperty(PropertyName = "@ICMS_vICMSOp")]
        public decimal @ICMS_vICMSOp { get; set; }

        /// <summary>
        /// Percentual do diferimento
        /// </summary>
        [JsonProperty(PropertyName = "@ICMS_pDif")]
        public decimal @ICMS_pDif { get; set; }

        /// <summary>
        /// Valor do ICMS diferido
        /// </summary>
        [JsonProperty(PropertyName = "@ICMS_vICMSDif")]
        public decimal @ICMS_vICMSDif { get; set; }

        /// <summary>
        /// Valor do ICMS
        /// </summary>
        [JsonProperty(PropertyName = "@ICMS_vICMS")]
        public decimal @ICMS_vICMS { get; set; }

        /// <summary> 
        /// Modalidade de determinação da BC do ICMS ST
        /// 
        /// <para>0 - Preço tabelado ou máximo sugerido;</para> 
        /// <para>1 - Lista Negativa (valor);</para> 
        /// <para>2 - Lista Positiva (valor);</para> 
        /// <para>3 - Lista Neutra (valor);</para> 
        /// <para>4 - Margem Valor Agregado (%);</para> 
        /// <para>5 - Pauta (valor);</para> 
        /// </summary>
        [JsonProperty(PropertyName = "@ICMS_modBCST")]
        public int @ICMS_modBCST { get; set; }

        /// <summary> 
        /// Margem de Valor Agregado - Percentual da margem de valor Adicionado do ICMS Substituição Tributária
        /// 
        /// <para>Margem de Valor Agregado, ou simplesmente MVA, é um dos componentes do cálculo</para> 
        /// <para>do imposto devido nas operações sujeitas à substituição tributária.</para> 
        /// <para>Em alguns estados, como São Paulo, é chamado de IVA, ou Índice de Valor Agregado.</para> 
        /// </summary> 
        [JsonProperty(PropertyName = "@ICMS_pMVAST")]
        public decimal @ICMS_pMVAST { get; set; }

        /// <summary>
        /// Valor da BC do ICMS ST
        /// </summary>
        [JsonProperty(PropertyName = "@ICMS_vBCST")]
        public decimal @ICMS_vBCST { get; set; }


        /// <summary>
        /// Percentual da Redução de BC do ICMS Substituição Tributária
        /// </summary>
        [JsonProperty(PropertyName = "@ICMS_pRedBCST")]
        public decimal @ICMS_pRedBCST { get; set; }

        /// <summary>
        /// Alíquota do imposto do ICMS Substituição Tributária
        /// </summary>
        [JsonProperty(PropertyName = "@ICMS_pICMSST")]
        public decimal @ICMS_pICMSST { get; set; }

        /// <summary>
        /// Valor do ICMS Substituição Tributária
        /// </summary>
        [JsonProperty(PropertyName = "@ICMS_vICMSST")]
        public decimal @ICMS_vICMSST { get; set; }
        #endregion

        #region Variáveis do ICMS Interestadual
        /// <summary>
        /// Valor da Base de Cálculo do ICMS na UF de destino.
        /// </summary>
        [JsonProperty(PropertyName = "@ICMS_Inter_vBCUFDest")]
        public decimal @ICMS_Inter_vBCUFDest { get; set; }

        /// <summary> 
        /// Percentual adicional inserido na alíquota interna da UF de destino, relativo ao Fundo de Combate à Pobreza (FCP) naquela UF.
        /// 
        /// <para>Nota: Percentual máximo de 2%, conforme a legislação.</para> 
        /// </summary>
        [JsonProperty(PropertyName = "@ICMS_Inter_pFCPUFDest")]
        public decimal @ICMS_Inter_pFCPUFDest { get; set; }

        /// <summary> 
        /// Alíquota adotada nas operações internas na UF de destino para o produto / mercadoria.
        /// 
        /// <para>A alíquota do Fundo de Combate a Pobreza, se existente para o produto / mercadoria, deve ser informada no campo próprio (pFCPUFDest) não devendo ser somada à essa alíquota interna.</para> 
        /// </summary>
        [JsonProperty(PropertyName = "@ICMS_Inter_pICMSUFDest")]
        public decimal @ICMS_Inter_pICMSUFDest { get; set; }

        /// <summary> 
        /// Alíquota interestadual de acordo com as UF envolvidas 
        /// 
        /// <para>4% alíquota interestadual para produtos importados</para> 
        /// <para>7% para os Estados de origem do Sul e Sudeste (exceto ES), destinado para os Estados do Norte, Nordeste, Centro-Oeste e Espírito Santo</para> 
        /// <para>12% para os demais casos</para> 
        /// </summary>
        [JsonProperty(PropertyName = "@ICMS_Inter_pICMSInter")]
        public decimal @ICMS_Inter_pICMSInter { get; set; }

        /// <summary> 
        /// Percentual provisório de partilha do ICMS Interestadual
        /// 
        /// <para>40% em 2016;</para> 
        /// <para>60% em 2017;</para> 
        /// <para>80% em 2018;</para> 
        /// <para>100% a partir de 2019.</para> 
        /// </summary>
        [JsonProperty(PropertyName = "@ICMS_Inter_pICMSInterPart")]
        public decimal @ICMS_Inter_pICMSInterPart { get; set; } = 100;

        /// <summary> 
        /// Valor do ICMS relativo ao Fundo de Combate à Pobreza (FCP)
        /// </summary>
        [JsonProperty(PropertyName = "@ICMS_Inter_vFCP")]
        public decimal @ICMS_Inter_vFCP { get; set; }

        /// <summary> 
        /// Valor do FCP retido por substituição tributária
        /// </summary>
        [JsonProperty(PropertyName = "@ICMS_Inter_vFCPST")]
        public decimal @ICMS_Inter_vFCPST { get; set; }

        /// <summary> 
        /// Valor do ICMS relativo ao Fundo de Combate à Pobreza (FCP) retido por substituição tributária
        /// </summary>
        [JsonProperty(PropertyName = "@ICMS_Inter_vFCPSTRet")]
        public decimal @ICMS_Inter_vFCPSTRet { get; set; }

        /// <summary> 
        /// Valor do ICMS relativo ao Fundo de Combate à Pobreza (FCP) da UF de destino.
        /// </summary>
        [JsonProperty(PropertyName = "@ICMS_Inter_vFCPUFDest")]
        public decimal @ICMS_Inter_vFCPUFDest { get; set; }

        /// <summary> 
        /// Valor do ICMS Interestadual para a UF de destino (sem o valor do ICMS relativo ao FCP).
        /// </summary>
        [JsonProperty(PropertyName = "@ICMS_Inter_vICMSUFDest")]
        public decimal @ICMS_Inter_vICMSUFDest { get; set; }

        /// <summary> 
        /// DIFAL Com cálculo por dentro
        /// 
        /// <para>Sim/Não</para> 
        /// <para>Estados que exigem o cálculo diferenciado são: RO, PA, TO, PE, AL, SE, BA, MG, PR, SC e RS.</para> 
        /// </summary>
        [JsonProperty(PropertyName = "@ICMS_Inter_DifalPorDentro")]
        public string @ICMS_Inter_DifalPorDentro { get; set; }

        /// <summary> 
        /// Valor do ICMS Interestadual para a UF do emitente.
        /// 
        /// <para>Nota: A partir de 2019, este valor será zero.</para> 
        /// </summary>
        [JsonProperty(PropertyName = "@ICMS_Inter_vICMSUFRemet")]
        public decimal @ICMS_Inter_vICMSUFRemet { get; set; } = 0;

        #endregion

        #region Variáveis do Simples Nacional

        /// <summary> 
        /// Código de Situação da Operação – Simples Nacional
        /// 
        /// <para>101 - Tributada pelo Simples Nacional com permissão de crédito;</para> 
        /// <para>102 - Tributada pelo Simples Nacional sem permissão de crédito;</para> 
        /// <para>103 - Isenção do ICMS no Simples Nacional para faixa de receita bruta;</para> 
        /// <para>201 - Tributada pelo Simples Nacional com permissão de crédito e com cobrança do ICMS por substituição tributária;</para> 
        /// <para>202 - Tributada pelo Simples Nacional sem permissão de crédito e com cobrança do ICMS por substituição tributária;</para> 
        /// <para>203 - Isenção do ICMS no Simples Nacional para faixa de receita bruta e com cobrança do ICMS por substituição tributária;</para> 
        /// <para>300 - Imune;</para> 
        /// <para>400 - Não tributada pelo Simples Nacional;</para> 
        /// <para>500 - ICMS cobrado anteriormente por substituição tributária (substituído) ou por antecipação;</para> 
        /// <para>900 - Outros.</para> 
        /// </summary>
        [JsonProperty(PropertyName = "@SN_CSOSN")]
        public string @SN_CSOSN { get; set; } = "";

        /// <summary>
        /// Alíquota aplicável de cálculo do crédito (Simples Nacional)
        /// </summary>
        [JsonProperty(PropertyName = "@SN_pCredSN")]
        public decimal @SN_pCredSN { get; set; }

        /// <summary>
        /// Valor crédito do ICMS que pode ser aproveitado nos termos do art. 23 da LC 123 (Simples Nacional)
        /// </summary>
        [JsonProperty(PropertyName = "@SN_vCredICMSSN")]
        public decimal @SN_vCredICMSSN { get; set; }
        #endregion

        #region Variáveis do IPI

        /// <summary> 
        /// Código de Enquadramento Legal do IPI (tabela a ser criada pela RFB)
        /// 
        /// <para>Preenchimento conforme Atos Normativos editados pela Receita Federal</para> 
        /// </summary>
        [JsonProperty(PropertyName = "@IPI_cEnq")]
        public string @IPI_cEnq { get; set; } = "";

        /// <summary>
        /// CNPJ do produtor da mercadoria, quando diferente do emitente. Somente para os casos de exportação direta ou indireta.
        /// </summary>
        [JsonProperty(PropertyName = "@IPI_CNPJProd")]
        public string @IPI_CNPJProd { get; set; } = "";

        /// <summary> 
        /// Código do selo de controle IPI
        /// 
        /// <para>Preenchimento conforme Atos Normativos editados pela Receita Federal</para> 
        /// </summary>
        [JsonProperty(PropertyName = "@IPI_cSelo")]
        public string @IPI_cSelo { get; set; } = "";

        /// <summary>
        /// Quantidade de selo de controle
        /// </summary>
        [JsonProperty(PropertyName = "@IPI_qSelo")]
        public string @IPI_qSelo { get; set; } = "";

        /// <summary> 
        /// Código da situação tributária do IPI
        /// 
        /// <para>00 - Entrada com recuperação de crédito;</para> 
        /// <para>01 - Entrada tributada com alíquota zero;</para> 
        /// <para>02 - Entrada isenta;</para> 
        /// <para>03 - Entrada não-tributada;</para> 
        /// <para>04 - Entrada imune;</para> 
        /// <para>05 - Entrada com suspensão;</para> 
        /// <para>49 - Outras entradas;</para> 
        /// <para>50 - Saída tributada;</para> 
        /// <para>51 - Saída tributada com alíquota zero;</para> 
        /// <para>52 - Saída isenta;</para> 
        /// <para>53 - Saída não-tributada;</para> 
        /// <para>54 - Saída imune;</para> 
        /// <para>55 - Saída com suspensão;</para> 
        /// <para>99 - Outras saídas.</para> 
        /// </summary>
        [JsonProperty(PropertyName = "@IPI_CST")]
        public string @IPI_CST { get; set; } = "";

        /// <summary> 
        /// Valor da Base de Cálculo do IPI
        /// 
        /// <para>Cálculo do IPI por alíquota.</para> 
        /// </summary>
        [JsonProperty(PropertyName = "@IPI_vBC")]
        public decimal @IPI_vBC { get; set; }

        /// <summary> 
        /// Alíquota do IPI
        /// 
        /// <para>Cálculo do IPI por alíquota.</para> 
        /// </summary>
        [JsonProperty(PropertyName = "@IPI_pIPI")]
        public decimal @IPI_pIPI { get; set; }

        /// <summary> 
        /// Quantidade total na unidade padrão para tributação
        /// 
        /// <para>Cálculo do IPI por unidade.</para> 
        /// </summary>
        [JsonProperty(PropertyName = "@IPI_qUnid")]
        public decimal @IPI_qUnid { get; set; }

        /// <summary> 
        /// Valor por Unidade Tributável
        /// 
        /// <para>Cálculo do IPI por unidade.</para> 
        /// </summary>
        [JsonProperty(PropertyName = "@IPI_vUnid")]
        public decimal @IPI_vUnid { get; set; }

        /// <summary>
        /// Valor do IPI
        /// </summary>
        [JsonProperty(PropertyName = "@IPI_vIPI")]
        public decimal @IPI_vIPI { get; set; }

        /// <summary>
        /// Valor do IPI devolvido
        /// </summary>
        [JsonProperty(PropertyName = "@IPI_vIPIDevol")]
        public decimal @IPI_vIPIDevol { get; set; }
        #endregion

        #region Variáveis do II

        /// <summary> 
        /// Valor BC do Imposto de Importação
        /// </summary>
        [JsonProperty(PropertyName = "@II_vBC")]
        public decimal @II_vBC { get; set; }


        /// <summary> 
        /// Valor Imposto sobre Operações Financeiras
        /// </summary>
        [JsonProperty(PropertyName = "@II_vIOF")]
        public decimal @II_vIOF { get; set; }


        /// <summary> 
        /// Aliquota do Imposto de Importação
        /// </summary>
        [JsonProperty(PropertyName = "@II_pII")]
        public decimal @II_pII { get; set; }

        /// <summary> 
        /// Valor despesas aduaneiras
        /// </summary>
        [JsonProperty(PropertyName = "@II_vDespAdu")]
        public decimal @II_vDespAdu { get; set; }

        /// <summary> 
        /// Valor Imposto de Importação
        /// </summary>
        [JsonProperty(PropertyName = "@II_vII")]
        public decimal @II_vII { get; set; }

        /// <summary> 
        /// Valor Imposto sobre Operações Financeiras
        /// </summary>
        [JsonProperty(PropertyName = "@IPI_vIOF")]
        public decimal @IPI_vIOF { get; set; }
        #endregion

        #region Variáveis do PIS

        /// <summary> 
        /// Código de Situação Tributária do PIS
        /// 
        /// <para>01 - Operação Tributável (base de cálculo = valor da operação alíquota normal (cumulativo/não cumulativo));</para> 
        /// <para>02 - Operação Tributável (base de cálculo = valor da operação (alíquota diferenciada));</para> 
        /// <para>03 - Operação Tributável (base de cálculo = quantidade vendida x alíquota por unidade de produto);</para> 
        /// <para>04 - Operação Tributável (tributação monofásica (alíquota zero));</para> 
        /// <para>05 - Operação Tributável (Substituição Tributária);</para> 
        /// <para>06 - Operação Tributável (alíquota zero);</para> 
        /// <para>07 - Operação Isenta da Contribuição;</para> 
        /// <para>08 - Operação Sem Incidência da Contribuição;</para> 
        /// <para>09 - Operação com Suspensão da Contribuição;</para> 
        /// <para>49 - Outras Operações de Saída;</para> 
        /// <para>50 - Operação com Direito a Crédito - Vinculada Exclusivamente a Receita Tributada no Mercado Interno;</para> 
        /// <para>51 - Operação com Direito a Crédito - Vinculada Exclusivamente a Receita Não Tributada no Mercado Interno;</para> 
        /// <para>52 - Operação com Direito a Crédito – Vinculada Exclusivamente a Receita de Exportação;</para> 
        /// <para>53 - Operação com Direito a Crédito - Vinculada a Receitas Tributadas e Não-Tributadas no Mercado Interno;</para> 
        /// <para>54 - Operação com Direito a Crédito - Vinculada a Receitas Tributadas no Mercado Interno e de Exportação;</para> 
        /// <para>55 - Operação com Direito a Crédito - Vinculada a Receitas Não-Tributadas no Mercado Interno e de Exportação;</para> 
        /// <para>56 - Operação com Direito a Crédito - Vinculada a Receitas Tributadas e Não-Tributadas no Mercado Interno, e de Exportação;</para> 
        /// <para>60 - Crédito Presumido - Operação de Aquisição Vinculada Exclusivamente a Receita Tributada no Mercado Interno;</para> 
        /// <para>61 - Crédito Presumido - Operação de Aquisição Vinculada Exclusivamente a Receita Não-Tributada no Mercado Interno;</para> 
        /// <para>62 - Crédito Presumido - Operação de Aquisição Vinculada Exclusivamente a Receita de Exportação.</para> 
        /// </summary>
        [JsonProperty(PropertyName = "@PIS_CST")]
        public string @PIS_CST { get; set; } = "";

        /// <summary> 
        /// Valor da Base de Cálculo do PIS
        /// 
        /// <para>Cálculo do PIS por Base de Cálculo e Alíquota em percentual</para> 
        /// </summary>
        [JsonProperty(PropertyName = "@PIS_vBC")]
        public decimal @PIS_vBC { get; set; }

        /// <summary> 
        /// Alíquota do PIS (em percentual)
        /// 
        /// <para>Cálculo do PIS por Base de Cálculo e Alíquota em percentual</para> 
        /// </summary>
        [JsonProperty(PropertyName = "@PIS_pPIS")]
        public decimal @PIS_pPIS { get; set; }

        /// <summary> 
        /// Quantidade Vendida
        /// 
        /// <para>Cálculo do PIS por Quantidade Vendida e Alíquota em reais</para> 
        /// </summary>
        [JsonProperty(PropertyName = "@PIS_qBCProd")]
        public decimal @PIS_qBCProd { get; set; }

        /// <summary> 
        /// Alíquota do PIS (em reais)
        /// 
        /// <para>Cálculo do PIS por Quantidade Vendida e Alíquota em reais</para> 
        /// </summary>
        [JsonProperty(PropertyName = "@PIS_vAliqProd")]
        public decimal @PIS_vAliqProd { get; set; }

        /// <summary> 
        /// Valor do PIS
        /// </summary>
        [JsonProperty(PropertyName = "@PIS_vPIS")]
        public decimal @PIS_vPIS { get; set; }
        #endregion

        #region Variáveis da COFINS

        /// <summary> 
        /// Código de Situação Tributária da COFINS
        /// 
        /// <para>01 - Operação Tributável (base de cálculo = valor da operação alíquota normal (cumulativo/não cumulativo));</para> 
        /// <para>02 - Operação Tributável (base de cálculo = valor da operação (alíquota diferenciada));</para> 
        /// <para>03 - Operação Tributável (base de cálculo = quantidade vendida x alíquota por unidade de produto);</para> 
        /// <para>04 - Operação Tributável (tributação monofásica (alíquota zero));</para> 
        /// <para>05 - Operação Tributável (Substituição Tributária);</para> 
        /// <para>06 - Operação Tributável (alíquota zero);</para> 
        /// <para>07 - Operação Isenta da Contribuição;</para> 
        /// <para>08 - Operação Sem Incidência da Contribuição;</para> 
        /// <para>09 - Operação com Suspensão da Contribuição;</para> 
        /// <para>49 - Outras Operações de Saída;</para> 
        /// <para>50 - Operação com Direito a Crédito - Vinculada Exclusivamente a Receita Tributada no Mercado Interno;</para> 
        /// <para>51 - Operação com Direito a Crédito - Vinculada Exclusivamente a Receita Não Tributada no Mercado Interno;</para> 
        /// <para>52 - Operação com Direito a Crédito – Vinculada Exclusivamente a Receita de Exportação;</para> 
        /// <para>53 - Operação com Direito a Crédito - Vinculada a Receitas Tributadas e Não-Tributadas no Mercado Interno;</para> 
        /// <para>54 - Operação com Direito a Crédito - Vinculada a Receitas Tributadas no Mercado Interno e de Exportação;</para> 
        /// <para>55 - Operação com Direito a Crédito - Vinculada a Receitas Não-Tributadas no Mercado Interno e de Exportação;</para> 
        /// <para>56 - Operação com Direito a Crédito - Vinculada a Receitas Tributadas e Não-Tributadas no Mercado Interno, e de Exportação;</para> 
        /// <para>60 - Crédito Presumido - Operação de Aquisição Vinculada Exclusivamente a Receita Tributada no Mercado Interno;</para> 
        /// <para>61 - Crédito Presumido - Operação de Aquisição Vinculada Exclusivamente a Receita Não-Tributada no Mercado Interno;</para> 
        /// <para>62 - Crédito Presumido - Operação de Aquisição Vinculada Exclusivamente a Receita de Exportação.</para> 
        /// </summary>
        [JsonProperty(PropertyName = "@COFINS_CST")]
        public string @COFINS_CST { get; set; } = "";

        /// <summary> 
        /// Valor da Base de Cálculo da COFINS
        /// 
        /// <para>Cálculo da COFINS por Base de Cálculo e Alíquota em percentual</para> 
        /// </summary>
        [JsonProperty(PropertyName = "@COFINS_vBC")]
        public decimal @COFINS_vBC { get; set; }

        /// <summary> 
        /// Alíquota da COFINS (em percentual)
        /// 
        /// <para>Cálculo da COFINS por Base de Cálculo e Alíquota em percentual</para> 
        /// </summary>
        [JsonProperty(PropertyName = "@COFINS_pCOFINS")]
        public decimal @COFINS_pCOFINS { get; set; }

        /// <summary> 
        /// Quantidade Vendida
        /// 
        /// <para>Cálculo da COFINS por Quantidade Vendida e Alíquota em reais</para> 
        /// </summary>
        [JsonProperty(PropertyName = "@COFINS_qBCProd")]
        public decimal @COFINS_qBCProd { get; set; }

        /// <summary> 
        /// Alíquota da COFINS (em reais)
        /// 
        /// <para>Cálculo da COFINS por Quantidade Vendida e Alíquota em reais</para> 
        /// </summary>
        [JsonProperty(PropertyName = "@COFINS_vAliqProd")]
        public decimal @COFINS_vAliqProd { get; set; }

        /// <summary> 
        /// Valor da COFINS
        /// </summary>
        [JsonProperty(PropertyName = "@COFINS_vCOFINS")]
        public decimal @COFINS_vCOFINS { get; set; }
        #endregion

        #region Variáveis do ISSQN

        /// <summary> 
        /// Valor da Base de Cálculo do ISSQN
        /// </summary>
        [JsonProperty(PropertyName = "@ISSQN_vBC")]
        public decimal @ISSQN_vBC { get; set; }

        /// <summary> 
        /// Alíquota do ISSQN
        /// </summary>
        [JsonProperty(PropertyName = "@ISSQN_vAliq")]
        public decimal @ISSQN_vAliq { get; set; }

        /// <summary> 
        /// Código IBGE do município de ocorrência do fato gerador do ISSQN
        /// </summary>
        [JsonProperty(PropertyName = "@ISSQN_cMunFG")]
        public string @ISSQN_cMunFG { get; set; } = "";

        /// <summary> 
        /// Item da Lista de Serviços no padrão ABRASF (Formato: NN.NN)
        /// </summary>
        [JsonProperty(PropertyName = "@ISSQN_cListServ")]
        public string @ISSQN_cListServ { get; set; } = "";

        /// <summary> 
        /// Valor dedução para redução da Base de Cálculo
        /// </summary>
        [JsonProperty(PropertyName = "@ISSQN_vDeducao")]
        public decimal @ISSQN_vDeducao { get; set; }

        /// <summary> 
        /// Valor outras retenções
        /// </summary>
        [JsonProperty(PropertyName = "@ISSQN_vOutro")]
        public decimal @ISSQN_vOutro { get; set; }

        /// <summary> 
        /// Valor desconto incondicionado
        /// </summary>
        [JsonProperty(PropertyName = "@ISSQN_vDescIncond")]
        public decimal @ISSQN_vDescIncond { get; set; }

        /// <summary> 
        /// Valor desconto condicionado
        /// </summary>
        [JsonProperty(PropertyName = "@ISSQN_vDescCond")]
        public decimal @ISSQN_vDescCond { get; set; }

        /// <summary> 
        /// Valor retenção ISS
        /// </summary>
        [JsonProperty(PropertyName = "@ISSQN_vISSRet")]
        public decimal @ISSQN_vISSRet { get; set; }

        /// <summary> 
        /// Indicador da exigibilidade do ISS
        /// 
        /// <para>1 - Exigível;</para> 
        /// <para>2 - Não incidência;</para> 
        /// <para>3 - Isenção;</para> 
        /// <para>4 - Exportação;</para> 
        /// <para>5 - Imunidade;</para> 
        /// <para>6 - Exigibilidade Suspensa por Decisão Judicial;</para> 
        /// <para>7 - Exigibilidade Suspensa por Processo Administrativo.</para> 
        /// </summary>
        [JsonProperty(PropertyName = "@ISSQN_indISS")]
        public int @ISSQN_indISS { get; set; }

        /// <summary> 
        /// Código do serviço prestado dentro do município
        /// </summary>
        [JsonProperty(PropertyName = "@ISSQN_cServico")]
        public string @ISSQN_cServico { get; set; } = "";

        /// <summary> 
        /// Código do Município de incidência do imposto
        /// </summary>
        [JsonProperty(PropertyName = "@ISSQN_cMun")]
        public string @ISSQN_cMun { get; set; } = "";

        /// <summary> 
        /// Código do País onde o serviço foi prestado
        /// </summary>
        [JsonProperty(PropertyName = "@ISSQN_cPais")]
        public string @ISSQN_cPais { get; set; } = "";

        /// <summary> 
        /// Número do processo judicial ou administrativo de suspensão da exigibilidade
        /// </summary>
        [JsonProperty(PropertyName = "@ISSQN_nProcesso")]
        public string @ISSQN_nProcesso { get; set; } = "";

        /// <summary> 
        /// Indicador de incentivo Fiscal (1=Sim; 2=Não;)
        /// </summary>
        [JsonProperty(PropertyName = "@ISSQN_indIncentivo")]
        public int @ISSQN_indIncentivo { get; set; }

        #endregion

        /// <summary> 
        /// Valor estimado total de impostos federais, estaduais e municipais
        /// </summary>
        [JsonProperty(PropertyName = "@vTotTrib")]
        public decimal @vTotTrib { get; set; }

    }
}
