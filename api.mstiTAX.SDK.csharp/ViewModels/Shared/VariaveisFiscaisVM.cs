using Newtonsoft.Json;
using System.Runtime.InteropServices;

namespace api.mstiTAX.SDK.csharp.ViewModels.Shared
{
    /// <summary>
    /// Variáveis fiscais que podem ser utilizadas para construção de fórmulas ou expressões das regras
    /// </summary>
    [ComVisible(true)]
    [ClassInterface(ClassInterfaceType.AutoDual)]
    [AutoGuid]
    public class VariaveisFiscaisVM
    {
        #region Atributos do item fiscal
        /// <summary>
        /// Código Fiscal de Operações e Prestações
        /// </summary>
        [JsonProperty(PropertyName = "@CFOP")]
        public string @CFOP { get; set; } = "";

        /// <summary>
        /// NCM - Código da Nomenclatura Comum no Mercosul
        /// </summary>
        [JsonProperty(PropertyName = "@NCM")]
        public string @NCM { get; set; } = "";

        /// <summary>
        /// Código Especificador da Substituição Tributária
        /// </summary>
        [JsonProperty(PropertyName = "@CEST")]
        public string @CEST { get; set; } = "";

        /// <summary>
        /// Código de Benefício Fiscal utilizado pela UF, aplicado ao item
        /// <para></para>
        /// 
        /// Obs.: Deve ser utilizado o mesmo código adotado na EFD e outras declarações, nas UF que o exigem. (Incluído na NT 2016/002)
        /// </summary>
        [JsonProperty(PropertyName = "@cBenef")]
        public string @cBenef { get; set; } = "";

        /// <summary>
        /// Valor Total Bruto do Produto
        /// </summary>
        [JsonProperty(PropertyName = "@vProd")]
        public double @vProd { get; set; }

        /// <summary>
        /// Valor Total do Frete
        /// </summary>
        [JsonProperty(PropertyName = "@vFrete")]
        public double @vFrete { get; set; }

        /// <summary>
        /// Valor Total do Seguro
        /// </summary>
        [JsonProperty(PropertyName = "@vSeg")]
        public double @vSeg { get; set; }

        /// <summary>
        /// Valor do Desconto
        /// </summary>
        [JsonProperty(PropertyName = "@vDesc")]
        public double @vDesc { get; set; }

        /// <summary>
        /// Outras despesas acessórias
        /// </summary>
        [JsonProperty(PropertyName = "@vOutro")]
        public double @vOutro { get; set; }

        /// <summary> 
        /// Classificação para subapuração do IBS na ZFM. - Tag [tpCredPresIBSZFM(I05k)]
        /// 
        /// <para>Classificação conforme percentuais definidos no art. 450, § 1º, da LC 214/25 para o cálculo do crédito presumido:</para> 
        /// <para>0 - Sem Crédito Presumido</para> 
        /// <para>1 - Bens de consumo final (55%)</para> 
        /// <para>2 - Bens de capital (75%)</para> 
        /// <para>3 - Bens intermediários (90,25%)</para> 
        /// <para>4 - Bens de informática e outros definidos em legislação (100%)</para> 
        /// </summary>
        [JsonProperty(PropertyName = "@tpCredPresIBSZFM")]
        public string @tpCredPresIBSZFM { get; set; } = "";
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
        public double @ICMS_pRedBC { get; set; }

        /// <summary>
        /// Valor do ICMS desonerado
        /// </summary>
        [JsonProperty(PropertyName = "@ICMS_vICMSDeson")]
        public double @ICMS_vICMSDeson { get; set; }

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
        public string @ICMS_motDesICMS { get; set; }

        /// <summary>
        /// Valor da base de cálculo do ICMS
        /// </summary>
        [JsonProperty(PropertyName = "@ICMS_vBC")]
        public double @ICMS_vBC { get; set; }

        /// <summary>
        /// Alíquota do ICMS
        /// </summary>
        [JsonProperty(PropertyName = "@ICMS_pICMS")]
        public double @ICMS_pICMS { get; set; }

        /// <summary>
        /// Valor do ICMS da Operação (Valor como se não tivesse o diferimento)
        /// </summary>
        [JsonProperty(PropertyName = "@ICMS_vICMSOp")]
        public double @ICMS_vICMSOp { get; set; }

        /// <summary>
        /// Percentual do diferimento
        /// </summary>
        [JsonProperty(PropertyName = "@ICMS_pDif")]
        public double @ICMS_pDif { get; set; }

        /// <summary>
        /// Valor do ICMS diferido
        /// </summary>
        [JsonProperty(PropertyName = "@ICMS_vICMSDif")]
        public double @ICMS_vICMSDif { get; set; }

        /// <summary>
        /// Valor do ICMS
        /// </summary>
        [JsonProperty(PropertyName = "@ICMS_vICMS")]
        public double @ICMS_vICMS { get; set; }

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
        public double @ICMS_pMVAST { get; set; }

        /// <summary>
        /// Valor da BC do ICMS ST
        /// </summary>
        [JsonProperty(PropertyName = "@ICMS_vBCST")]
        public double @ICMS_vBCST { get; set; }


        /// <summary>
        /// Percentual da Redução de BC do ICMS Substituição Tributária
        /// </summary>
        [JsonProperty(PropertyName = "@ICMS_pRedBCST")]
        public double @ICMS_pRedBCST { get; set; }

        /// <summary>
        /// Alíquota do imposto do ICMS Substituição Tributária
        /// </summary>
        [JsonProperty(PropertyName = "@ICMS_pICMSST")]
        public double @ICMS_pICMSST { get; set; }

        /// <summary>
        /// Valor do ICMS Substituição Tributária
        /// </summary>
        [JsonProperty(PropertyName = "@ICMS_vICMSST")]
        public double @ICMS_vICMSST { get; set; }
        #endregion

        #region Variáveis do ICMS Interestadual
        /// <summary>
        /// Valor da Base de Cálculo do ICMS na UF de destino.
        /// </summary>
        [JsonProperty(PropertyName = "@ICMS_Inter_vBCUFDest")]
        public double @ICMS_Inter_vBCUFDest { get; set; }

        /// <summary> 
        /// Percentual adicional inserido na alíquota interna da UF de destino, relativo ao Fundo de Combate à Pobreza (FCP) naquela UF.
        /// 
        /// <para>Nota: Percentual máximo de 2%, conforme a legislação.</para> 
        /// </summary>
        [JsonProperty(PropertyName = "@ICMS_Inter_pFCPUFDest")]
        public double @ICMS_Inter_pFCPUFDest { get; set; }

        /// <summary> 
        /// Alíquota adotada nas operações internas na UF de destino para o produto / mercadoria.
        /// 
        /// <para>A alíquota do Fundo de Combate a Pobreza, se existente para o produto / mercadoria, deve ser informada no campo próprio (pFCPUFDest) não devendo ser somada à essa alíquota interna.</para> 
        /// </summary>
        [JsonProperty(PropertyName = "@ICMS_Inter_pICMSUFDest")]
        public double @ICMS_Inter_pICMSUFDest { get; set; }

        /// <summary> 
        /// Alíquota interestadual de acordo com as UF envolvidas 
        /// 
        /// <para>4% alíquota interestadual para produtos importados</para> 
        /// <para>7% para os Estados de origem do Sul e Sudeste (exceto ES), destinado para os Estados do Norte, Nordeste, Centro-Oeste e Espírito Santo</para> 
        /// <para>12% para os demais casos</para> 
        /// </summary>
        [JsonProperty(PropertyName = "@ICMS_Inter_pICMSInter")]
        public double @ICMS_Inter_pICMSInter { get; set; }

        /// <summary> 
        /// Percentual provisório de partilha do ICMS Interestadual
        /// 
        /// <para>40% em 2016;</para> 
        /// <para>60% em 2017;</para> 
        /// <para>80% em 2018;</para> 
        /// <para>100% a partir de 2019.</para> 
        /// </summary>
        [JsonProperty(PropertyName = "@ICMS_Inter_pICMSInterPart")]
        public double @ICMS_Inter_pICMSInterPart { get; set; } = 100;

        /// <summary> 
        /// Valor do ICMS relativo ao Fundo de Combate à Pobreza (FCP)
        /// </summary>
        [JsonProperty(PropertyName = "@ICMS_Inter_vFCP")]
        public double @ICMS_Inter_vFCP { get; set; }

        /// <summary> 
        /// Valor do FCP retido por substituição tributária
        /// </summary>
        [JsonProperty(PropertyName = "@ICMS_Inter_vFCPST")]
        public double @ICMS_Inter_vFCPST { get; set; }

        /// <summary> 
        /// Valor do ICMS relativo ao Fundo de Combate à Pobreza (FCP) retido por substituição tributária
        /// </summary>
        [JsonProperty(PropertyName = "@ICMS_Inter_vFCPSTRet")]
        public double @ICMS_Inter_vFCPSTRet { get; set; }

        /// <summary> 
        /// Valor do ICMS relativo ao Fundo de Combate à Pobreza (FCP) da UF de destino.
        /// </summary>
        [JsonProperty(PropertyName = "@ICMS_Inter_vFCPUFDest")]
        public double @ICMS_Inter_vFCPUFDest { get; set; }

        /// <summary> 
        /// Valor do ICMS Interestadual para a UF de destino (sem o valor do ICMS relativo ao FCP).
        /// </summary>
        [JsonProperty(PropertyName = "@ICMS_Inter_vICMSUFDest")]
        public double @ICMS_Inter_vICMSUFDest { get; set; }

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
        public double @ICMS_Inter_vICMSUFRemet { get; set; } = 0;
        #endregion

        #region IMCS com Tributação Monofásica
        /// <summary>
        /// Quantidade tributada
        /// </summary>
        [JsonProperty(PropertyName = "@ICMS_Mono_qBCMono")]
        public double @ICMS_Mono_qBCMono { get; set; } = 0;

        /// <summary>
        /// Alíquota ad rem do imposto
        /// </summary>
        [JsonProperty(PropertyName = "@ICMS_Mono_adRemICMS")]
        public double @ICMS_Mono_adRemICMS { get; set; } = 0;

        /// <summary>
        /// Valor do ICMS próprio/devido
        /// </summary>
        [JsonProperty(PropertyName = "@ICMS_Mono_vICMSMono")]
        public double @ICMS_Mono_vICMSMono { get; set; } = 0;

        /// <summary>
        /// Quantidade tributada sujeita a retenção
        /// </summary>
        [JsonProperty(PropertyName = "@ICMS_Mono_qBCMonoReten")]
        public double @ICMS_Mono_qBCMonoReten { get; set; } = 0;

        /// <summary>
        /// Alíquota ad rem do imposto com retenção
        /// </summary>
        [JsonProperty(PropertyName = "@ICMS_Mono_adRemICMSReten")]
        public double @ICMS_Mono_adRemICMSReten { get; set; } = 0;

        /// <summary>
        /// Valor do ICMS com retenção
        /// </summary>
        [JsonProperty(PropertyName = "@ICMS_Mono_vICMSMonoReten")]
        public double @ICMS_Mono_vICMSMonoReten { get; set; } = 0;

        /// <summary>
        /// Percentual de redução do valor da alíquota ad rem do ICMS
        /// </summary>
        [JsonProperty(PropertyName = "@ICMS_Mono_pRedAdRem")]
        public double @ICMS_Mono_pRedAdRem { get; set; } = 0;

        /// <summary> 
        /// Motivo da redução do adrem
        /// 
        /// <para>1 - Transporte coletivo de passageiros;</para> 
        /// <para>9 - Outros;</para> 
        /// </summary>
        [JsonProperty(PropertyName = "@ICMS_Mono_motRedAdRem")]
        public string @ICMS_Mono_motRedAdRem { get; set; }

        /// <summary>
        /// Valor do ICMS da operação
        /// </summary>
        [JsonProperty(PropertyName = "@ICMS_Mono_vICMSMonoOp")]
        public double @ICMS_Mono_vICMSMonoOp { get; set; } = 0;

        /// <summary>
        /// Percentual do diferimento
        /// </summary>
        [JsonProperty(PropertyName = "@ICMS_Mono_pDif")]
        public double @ICMS_Mono_pDif { get; set; } = 0;

        /// <summary>
        /// Valor do ICMS diferido
        /// </summary>
        [JsonProperty(PropertyName = "@ICMS_Mono_vICMSMonoDif")]
        public double @ICMS_Mono_vICMSMonoDif { get; set; } = 0;

        /// <summary>
        /// Quantidade tributada diferida
        /// </summary>
        [JsonProperty(PropertyName = "@ICMS_Mono_qBCMonoDif")]
        public double @ICMS_Mono_qBCMonoDif { get; set; } = 0;

        /// <summary>
        /// Alíquota ad rem do imposto diferido
        /// </summary>
        [JsonProperty(PropertyName = "@ICMS_Mono_adRemICMSDif")]
        public double @ICMS_Mono_adRemICMSDif { get; set; } = 0;

        /// <summary>
        /// Quantidade tributada retida anteriormente
        /// </summary>
        [JsonProperty(PropertyName = "@ICMS_Mono_qBCMonoRet")]
        public double @ICMS_Mono_qBCMonoRet { get; set; } = 0;

        /// <summary>
        /// Alíquota ad rem do imposto retido anteriormente
        /// </summary>
        [JsonProperty(PropertyName = "@ICMS_Mono_adRemICMSRet")]
        public double @ICMS_Mono_adRemICMSRet { get; set; } = 0;

        /// <summary>
        /// Valor do ICMS retido anteriormente
        /// </summary>
        [JsonProperty(PropertyName = "@ICMS_Mono_vICMSMonoRet")]
        public double @ICMS_Mono_vICMSMonoRet { get; set; } = 0;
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
        public double @SN_pCredSN { get; set; }

        /// <summary>
        /// Valor crédito do ICMS que pode ser aproveitado nos termos do art. 23 da LC 123 (Simples Nacional)
        /// </summary>
        [JsonProperty(PropertyName = "@SN_vCredICMSSN")]
        public double @SN_vCredICMSSN { get; set; }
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
        public double @IPI_vBC { get; set; }

        /// <summary> 
        /// Alíquota do IPI
        /// 
        /// <para>Cálculo do IPI por alíquota.</para> 
        /// </summary>
        [JsonProperty(PropertyName = "@IPI_pIPI")]
        public double @IPI_pIPI { get; set; }

        /// <summary> 
        /// Quantidade total na unidade padrão para tributação
        /// 
        /// <para>Cálculo do IPI por unidade.</para> 
        /// </summary>
        [JsonProperty(PropertyName = "@IPI_qUnid")]
        public double @IPI_qUnid { get; set; }

        /// <summary> 
        /// Valor por Unidade Tributável
        /// 
        /// <para>Cálculo do IPI por unidade.</para> 
        /// </summary>
        [JsonProperty(PropertyName = "@IPI_vUnid")]
        public double @IPI_vUnid { get; set; }

        /// <summary>
        /// Valor do IPI
        /// </summary>
        [JsonProperty(PropertyName = "@IPI_vIPI")]
        public double @IPI_vIPI { get; set; }

        /// <summary>
        /// Valor do IPI devolvido
        /// </summary>
        [JsonProperty(PropertyName = "@IPI_vIPIDevol")]
        public double @IPI_vIPIDevol { get; set; }
        #endregion

        #region Variáveis do II
        /// <summary> 
        /// Valor BC do Imposto de Importação
        /// </summary>
        [JsonProperty(PropertyName = "@II_vBC")]
        public double @II_vBC { get; set; }

        /// <summary> 
        /// Valor Imposto sobre Operações Financeiras
        /// </summary>
        [JsonProperty(PropertyName = "@II_vIOF")]
        public double @II_vIOF { get; set; }

        /// <summary> 
        /// Aliquota do Imposto de Importação
        /// </summary>
        [JsonProperty(PropertyName = "@II_pII")]
        public double @II_pII { get; set; }

        /// <summary> 
        /// Valor despesas aduaneiras
        /// </summary>
        [JsonProperty(PropertyName = "@II_vDespAdu")]
        public double @II_vDespAdu { get; set; }

        /// <summary> 
        /// Valor Imposto de Importação
        /// </summary>
        [JsonProperty(PropertyName = "@II_vII")]
        public double @II_vII { get; set; }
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
        public double @PIS_vBC { get; set; }

        /// <summary> 
        /// Alíquota do PIS (em percentual)
        /// 
        /// <para>Cálculo do PIS por Base de Cálculo e Alíquota em percentual</para> 
        /// </summary>
        [JsonProperty(PropertyName = "@PIS_pPIS")]
        public double @PIS_pPIS { get; set; }

        /// <summary> 
        /// Quantidade Vendida
        /// 
        /// <para>Cálculo do PIS por Quantidade Vendida e Alíquota em reais</para> 
        /// </summary>
        [JsonProperty(PropertyName = "@PIS_qBCProd")]
        public double @PIS_qBCProd { get; set; }

        /// <summary> 
        /// Alíquota do PIS (em reais)
        /// 
        /// <para>Cálculo do PIS por Quantidade Vendida e Alíquota em reais</para> 
        /// </summary>
        [JsonProperty(PropertyName = "@PIS_vAliqProd")]
        public double @PIS_vAliqProd { get; set; }

        /// <summary> 
        /// Valor do PIS
        /// </summary>
        [JsonProperty(PropertyName = "@PIS_vPIS")]
        public double @PIS_vPIS { get; set; }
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
        public double @COFINS_vBC { get; set; }

        /// <summary> 
        /// Alíquota da COFINS (em percentual)
        /// 
        /// <para>Cálculo da COFINS por Base de Cálculo e Alíquota em percentual</para> 
        /// </summary>
        [JsonProperty(PropertyName = "@COFINS_pCOFINS")]
        public double @COFINS_pCOFINS { get; set; }

        /// <summary> 
        /// Quantidade Vendida
        /// 
        /// <para>Cálculo da COFINS por Quantidade Vendida e Alíquota em reais</para> 
        /// </summary>
        [JsonProperty(PropertyName = "@COFINS_qBCProd")]
        public double @COFINS_qBCProd { get; set; }

        /// <summary> 
        /// Alíquota da COFINS (em reais)
        /// 
        /// <para>Cálculo da COFINS por Quantidade Vendida e Alíquota em reais</para> 
        /// </summary>
        [JsonProperty(PropertyName = "@COFINS_vAliqProd")]
        public double @COFINS_vAliqProd { get; set; }

        /// <summary> 
        /// Valor da COFINS
        /// </summary>
        [JsonProperty(PropertyName = "@COFINS_vCOFINS")]
        public double @COFINS_vCOFINS { get; set; }
        #endregion

        #region Variáveis do IS (Imposto Seletivo)
        /// <summary> 
        /// Código de Situação Tributária do Imposto Seletivo - Tag [CSTIS(UB02)]
        /// </summary>
        [JsonProperty(PropertyName = "@IS_CST")]
        public string @IS_CST { get; set; } = "";

        /// <summary> 
        /// Código de Classificação Tributária do Imposto Seletivo - Tag [cClassTribIS(UB03)]
        /// </summary>
        [JsonProperty(PropertyName = "@IS_cClassTribIS")]
        public string @IS_cClassTribIS { get; set; } = "";

        /// <summary> 
        /// Valor da Base de Cálculo do Imposto Seletivo - Tag [vBCIS(UB05)]
        /// </summary>
        [JsonProperty(PropertyName = "@IS_vBC")]
        public double @IS_vBC { get; set; } = 0;

        /// <summary> 
        /// Alíquota do Imposto Seletivo (percentual) - Tag [pIS(UB06)]
        /// </summary>
        [JsonProperty(PropertyName = "@IS_pIS")]
        public double @IS_pIS { get; set; } = 0;

        /// <summary> 
        /// Alíquota específica por unidade de medida apropriada (unidade) - Tag [pISEspec(UB07)]
        /// </summary>
        [JsonProperty(PropertyName = "@IS_pISEspec")]
        public double @IS_pISEspec { get; set; } = 0;

        /// <summary> 
        /// Unidade de Medida Tributável - Tag [uTrib(UB09)]
        /// </summary>
        [JsonProperty(PropertyName = "@IS_uTrib")]
        public string @IS_uTrib { get; set; } = "";

        /// <summary> 
        /// Quantidade Tributável - Tag [qTrib(UB10)]
        /// </summary>
        [JsonProperty(PropertyName = "@IS_qTrib")]
        public double @IS_qTrib { get; set; } = 0;

        /// <summary> 
        /// Valor do Imposto Seletivo - Tag [vIS(UB11)]
        /// </summary>
        [JsonProperty(PropertyName = "@IS_vIS")]
        public double @IS_vIS { get; set; } = 0;

        #endregion

        #region Variáveis do IBS (Imposto de Bens e Serviços) e CBS (Contribuições de Bens e Serviços)
        
        #region gIBSCBS
        /// <summary> 
        /// Código de Situação Tributária do IBS e CBS - Tag [CST(UB13)]
        /// </summary> 
        [JsonProperty(PropertyName = "@IBSCBS_CST")]
        public string @IBSCBS_CST { get; set; } = "";

        /// <summary>
        /// Código de Classificação Tributária do IBS e CBS - Tag [cClassTrib(UB14)]
        /// </summary>
        [JsonProperty(PropertyName = "@IBSCBS_cClassTrib")]
        public string @IBSCBS_cClassTrib { get; set; } = "";

        /// <summary> 
        /// Indica a natureza da operação de doação, orientando a apuração e a geração de débitos ou estornos conforme o cenário - Tag [indDoacao(UB14a)]
        /// <para></para>
        /// Tag opcional. Informar "1" para sim
        /// </summary>
        [JsonProperty(PropertyName = "@IBSCBS_indDoacao")]
        public int @IBSCBS_indDoacao { get; set; } = 0;

        /// <summary>
        /// Base de cálculo do IBS e CBS - Tag [vBC(UB16)]
        /// </summary>
        [JsonProperty(PropertyName = "@IBSCBS_gIBSCBS_vBC")]
        public double @IBSCBS_gIBSCBS_vBC { get; set; } = 0;

        /// <summary>
        /// Alíquota do IBS de competência das UF - Tag [pIBSUF(UB18)]
        /// </summary>
        [JsonProperty(PropertyName = "@IBSCBS_gIBSCBS_gIBSUF_pIBSUF")]
        public double @IBSCBS_gIBSCBS_gIBSUF_pIBSUF { get; set; } = 0;

        /// <summary>
        /// Percentual do diferimento - Tag [pDif(UB22)]
        /// </summary>
        [JsonProperty(PropertyName = "@IBSCBS_gIBSCBS_gIBSUF_gDif_pDif")]
        public double @IBSCBS_gIBSCBS_gIBSUF_gDif_pDif { get; set; } = 0;

        /// <summary>
        /// Valor do Diferimento - Tag [vDif(UB23)]
        /// </summary>
        [JsonProperty(PropertyName = "@IBSCBS_gIBSCBS_gIBSUF_gDif_vDif")]
        public double @IBSCBS_gIBSCBS_gIBSUF_gDif_vDif { get; set; } = 0;

        /// <summary>
        /// Valor do tributo devolvido - Tag [vDevTrib(UB25)]
        /// </summary>
        [JsonProperty(PropertyName = "@IBSCBS_gIBSCBS_gIBSUF_gDevTrib_vDevTrib")]
        public double @IBSCBS_gIBSCBS_gIBSUF_gDevTrib_vDevTrib { get; set; } = 0;

        /// <summary>
        /// Percentual da redução de alíquota do cClassTrib - Tag [pRedAliq(UB27)]
        /// </summary>
        [JsonProperty(PropertyName = "@IBSCBS_gIBSCBS_gIBSUF_gRed_pRedAliq")]
        public double @IBSCBS_gIBSCBS_gIBSUF_gRed_pRedAliq { get; set; } = 0;

        /// <summary>
        /// Alíquota Efetiva do IBS de competência das UF que será aplicada a Base de Cálculo - Tag [pAliqEfet(UB28)]
        /// </summary>
        [JsonProperty(PropertyName = "@IBSCBS_gIBSCBS_gIBSUF_gRed_pAliqEfet")]
        public double @IBSCBS_gIBSCBS_gIBSUF_gRed_pAliqEfet { get; set; } = 0;

        /// <summary>
        /// Valor do IBS de competência da UF - Tag [vIBSUF(UB35)]
        /// </summary>
        [JsonProperty(PropertyName = "@IBSCBS_gIBSCBS_gIBSUF_vIBSUF")]
        public double @IBSCBS_gIBSCBS_gIBSUF_vIBSUF { get; set; } = 0;

        /// <summary>
        /// Alíquota do IBS de competência do Município - Tag [pIBSMun(UB37)]
        /// </summary>
        [JsonProperty(PropertyName = "@IBSCBS_gIBSCBS_gIBSMun_pIBSMun")]
        public double @IBSCBS_gIBSCBS_gIBSMun_pIBSMun { get; set; } = 0;

        /// <summary>
        /// Percentual do diferimento - Tag [pDif(UB41)]
        /// </summary>
        [JsonProperty(PropertyName = "@IBSCBS_gIBSCBS_gIBSMun_gDif_pDif")]
        public double @IBSCBS_gIBSCBS_gIBSMun_gDif_pDif { get; set; } = 0;

        /// <summary>
        /// Valor do Diferimento - Tag [vDif(UB42)]
        /// </summary>
        [JsonProperty(PropertyName = "@IBSCBS_gIBSCBS_gIBSMun_gDif_vDif")]
        public double @IBSCBS_gIBSCBS_gIBSMun_gDif_vDif { get; set; } = 0;

        /// <summary>
        /// Valor do tributo devolvido - Tag [vDevTrib(UB44)]
        /// </summary>
        [JsonProperty(PropertyName = "@IBSCBS_gIBSCBS_gIBSMun_gDevTrib_vDevTrib")]
        public double @IBSCBS_gIBSCBS_gIBSMun_gDevTrib_vDevTrib { get; set; } = 0;

        /// <summary>
        /// Percentual da redução de alíquota do cClassTrib - Tag [pRedAliq(UB46)]
        /// </summary>
        [JsonProperty(PropertyName = "@IBSCBS_gIBSCBS_gIBSMun_gRed_pRedAliq")]
        public double @IBSCBS_gIBSCBS_gIBSMun_gRed_pRedAliq { get; set; } = 0;

        /// <summary>
        /// Alíquota Efetiva do IBS de competência do Município que será aplicada a Base de Cálculo - Tag [pAliqEfet(UB47)]
        /// </summary>
        [JsonProperty(PropertyName = "@IBSCBS_gIBSCBS_gIBSMun_gRed_pAliqEfet")]
        public double @IBSCBS_gIBSCBS_gIBSMun_gRed_pAliqEfet { get; set; } = 0;

        /// <summary>
        /// Valor do IBS de competência do Município - Tag [vIBSMun(UB54)]
        /// </summary>
        [JsonProperty(PropertyName = "@IBSCBS_gIBSCBS_gIBSMun_vIBSMun")]
        public double @IBSCBS_gIBSCBS_gIBSMun_vIBSMun { get; set; } = 0;

        /// <summary>
        /// Valor do IBS - Tag [vIBS(UB54a)]
        /// Valor do IBS (soma de vIBSUF e vIBSMun). Quando houver crédito presumido com indicador “IndDeduzCredPres=1”, o vCredPres deve ser abatido desse valor.
        /// (vIBS = vIBSUF + vIBSMun – vCredPres (se indDeduzCredPres=1))
        /// </summary>
        [JsonProperty(PropertyName = "@IBSCBS_gIBSCBS_vIBS")]
        public double @IBSCBS_gIBSCBS_vIBS { get; set; } = 0;

        /// <summary>
        /// Alíquota da CBS - Tag [pCBS(UB56)]
        /// </summary>
        [JsonProperty(PropertyName = "@IBSCBS_gIBSCBS_gCBS_pCBS")]
        public double @IBSCBS_gIBSCBS_gCBS_pCBS { get; set; } = 0;

        /// <summary>
        /// Percentual do diferimento - Tag [pDif(UB60)]
        /// </summary>
        [JsonProperty(PropertyName = "@IBSCBS_gIBSCBS_gCBS_gDif_pDif")]
        public double @IBSCBS_gIBSCBS_gCBS_gDif_pDif { get; set; } = 0;

        /// <summary>
        /// Valor do diferimento - Tag [vDif(UB61)]
        /// </summary>
        [JsonProperty(PropertyName = "@IBSCBS_gIBSCBS_gCBS_gDif_vDif")]
        public double @IBSCBS_gIBSCBS_gCBS_gDif_vDif { get; set; } = 0;

        /// <summary>
        /// Valor do tributo devolvido - Tag [vDevTrib(UB63)]
        /// </summary>
        [JsonProperty(PropertyName = "@IBSCBS_gIBSCBS_gCBS_gDevTrib_vDevTrib")]
        public double @IBSCBS_gIBSCBS_gCBS_gDevTrib_vDevTrib { get; set; } = 0;

        /// <summary>
        /// Percentual da redução de alíquota do cClassTrib - Tag [pRedAliq(UB65)]
        /// </summary>
        [JsonProperty(PropertyName = "@IBSCBS_gIBSCBS_gCBS_gRed_pRedAliq")]
        public double @IBSCBS_gIBSCBS_gCBS_gRed_pRedAliq { get; set; } = 0;

        /// <summary>
        /// Alíquota Efetiva da CBS que será aplicada a Base de Cálculo - Tag [pAliqEfet(UB66)]
        /// </summary>
        [JsonProperty(PropertyName = "@IBSCBS_gIBSCBS_gCBS_gRed_pAliqEfet")]
        public double @IBSCBS_gIBSCBS_gCBS_gRed_pAliqEfet { get; set; } = 0;

        /// <summary>
        /// Valor da CBS - Tag [vCBS(UB67)]
        /// </summary>
        [JsonProperty(PropertyName = "@IBSCBS_gIBSCBS_gCBS_vCBS")]
        public double @IBSCBS_gIBSCBS_gCBS_vCBS { get; set; } = 0;

        /// <summary>
        /// Código de Situação Tributária do IBS e CBS - Tag [CSTReg(UB69)]
        /// </summary>
        [JsonProperty(PropertyName = "@IBSCBS_gIBSCBS_gTribRegular_CSTReg")]
        public string @IBSCBS_gIBSCBS_gTribRegular_CSTReg { get; set; } = "";

        /// <summary>
        /// Código de Classificação Tributária do IBS e CBS - Tag [cClassTribReg(UB70)]
        /// </summary>
        [JsonProperty(PropertyName = "@IBSCBS_gIBSCBS_gTribRegular_cClassTribReg")]
        public string @IBSCBS_gIBSCBS_gTribRegular_cClassTribReg { get; set; } = "";

        /// <summary>
        /// Valor da alíquota do IBS da UF - Tag [pAliqEfetRegIBSUF(UB71)]
        /// </summary>
        [JsonProperty(PropertyName = "@IBSCBS_gIBSCBS_gTribRegular_pAliqEfetRegIBSUF")]
        public double @IBSCBS_gIBSCBS_gTribRegular_pAliqEfetRegIBSUF { get; set; } = 0;

        /// <summary>
        /// Valor do Tributo do IBS da UF - Tag [vTribRegIBSUF(UB72)]
        /// </summary>
        [JsonProperty(PropertyName = "@IBSCBS_gIBSCBS_gTribRegular_vTribRegIBSUF")]
        public double @IBSCBS_gIBSCBS_gTribRegular_vTribRegIBSUF { get; set; } = 0;

        /// <summary>
        /// Valor da alíquota do IBS do Município - Tag [pAliqEfetRegIBSMun(UB72a)]
        /// </summary>
        [JsonProperty(PropertyName = "@IBSCBS_gIBSCBS_gTribRegular_pAliqEfetRegIBSMun")]
        public double @IBSCBS_gIBSCBS_gTribRegular_pAliqEfetRegIBSMun { get; set; } = 0;

        /// <summary>
        /// Valor do Tributo do IBS do Município - Tag [vTribRegIBSMun(UB72b)]
        /// </summary>
        [JsonProperty(PropertyName = "@IBSCBS_gIBSCBS_gTribRegular_vTribRegIBSMun")]
        public double @IBSCBS_gIBSCBS_gTribRegular_vTribRegIBSMun { get; set; } = 0;

        /// <summary>
        /// Valor da alíquota da CBS - Tag [pAliqEfetRegCBS(UB72c)]
        /// </summary>
        [JsonProperty(PropertyName = "@IBSCBS_gIBSCBS_gTribRegular_pAliqEfetRegCBS")]
        public double @IBSCBS_gIBSCBS_gTribRegular_pAliqEfetRegCBS { get; set; } = 0;

        /// <summary>
        /// Valor do Tributo da CBS - Tag [vTribRegCBS(UB72d)]
        /// </summary>
        [JsonProperty(PropertyName = "@IBSCBS_gIBSCBS_gTribRegular_vTribRegCBS")]
        public double @IBSCBS_gIBSCBS_gTribRegular_vTribRegCBS { get; set; } = 0;

        ///// <summary>
        ///// Código de Classificação do Crédito Presumido - Tag [cCredPres(UB74)]
        ///// </summary>
        //[JsonProperty(PropertyName = "@IBSCBS_gIBSCBS_gIBSCredPres_cCredPres")]
        //public string @IBSCBS_gIBSCBS_gIBSCredPres_cCredPres { get; set; } = "";

        ///// <summary>
        ///// Percentual do Crédito Presumido - Tag [pCredPres(UB75)]
        ///// </summary>
        //[JsonProperty(PropertyName = "@IBSCBS_gIBSCBS_gIBSCredPres_pCredPres")]
        //public double @IBSCBS_gIBSCBS_gIBSCredPres_pCredPres { get; set; } = 0;

        ///// <summary>
        ///// Valor do Crédito Presumido - Tag [vCredPres(UB76)]
        ///// </summary>
        //[JsonProperty(PropertyName = "@IBSCBS_gIBSCBS_gIBSCredPres_vCredPres")]
        //public double @IBSCBS_gIBSCBS_gIBSCredPres_vCredPres { get; set; } = 0;

        /// <summary>
        ///// Valor do Crédito Presumido em condição suspensiva - Tag [vCredPresCondSus(UB77)]
        ///// </summary>
        //[JsonProperty(PropertyName = "@IBSCBS_gIBSCBS_gIBSCredPres_vCredPresCondSus")]
        //public double @IBSCBS_gIBSCBS_gIBSCredPres_vCredPresCondSus { get; set; } = 0;

        ///// <summary>
        ///// Código de Classificação do Crédito Presumido - Tag [cCredPres(UB79)]
        ///// </summary>
        //[JsonProperty(PropertyName = "@IBSCBS_gIBSCBS_gCBSCredPres_cCredPres")]
        //public string @IBSCBS_gIBSCBS_gCBSCredPres_cCredPres { get; set; } = "";

        ///// <summary>
        ///// Percentual do Crédito Presumido - Tag [pCredPres(UB80)]
        ///// </summary>
        //[JsonProperty(PropertyName = "@IBSCBS_gIBSCBS_gCBSCredPres_pCredPres")]
        //public double @IBSCBS_gIBSCBS_gCBSCredPres_pCredPres { get; set; } = 0;

        ///// <summary>
        ///// Valor do Crédito Presumido - Tag [vCredPres(UB81)]
        ///// </summary>
        //[JsonProperty(PropertyName = "@IBSCBS_gIBSCBS_gCBSCredPres_vCredPres")]
        //public double @IBSCBS_gIBSCBS_gCBSCredPres_vCredPres { get; set; } = 0;

        ///// <summary>
        ///// Valor do Crédito Presumido em condição suspensiva - Tag [vCredPresCondSus(UB82)]
        ///// </summary>
        //[JsonProperty(PropertyName = "@IBSCBS_gIBSCBS_gCBSCredPres_vCredPresCondSus")]
        //public double @IBSCBS_gIBSCBS_gCBSCredPres_vCredPresCondSus { get; set; } = 0;

        #region UB82a - gTribCompraGov - Grupo de informações da composição do valor do IBS e da CBS em compras governamentais
        /// <summary>
        /// Alíquota do IBS de competência do Estado - Tag [pAliqIBSUF(UB82b)]
        /// </summary>
        [JsonProperty(PropertyName = "@IBSCBS_gIBSCBS_gTribCompraGov_pAliqIBSUF")]
        public double IBSCBS_gIBSCBS_gTribCompraGov_pAliqIBSUF { get; set; } = 0;

        /// <summary>
        /// Valor do Tributo do IBS da UF calculado - Tag [vTribIBSUF(UB82c)]
        /// </summary>
        [JsonProperty(PropertyName = "@IBSCBS_gIBSCBS_gTribCompraGov_vTribIBSUF")]
        public double @IBSCBS_gIBSCBS_gTribCompraGov_vTribIBSUF { get; set; } = 0;

        /// <summary>
        /// Alíquota do IBS de competência do Município - Tag [pAliqIBSMun(UB82d)]
        /// </summary>
        [JsonProperty(PropertyName = "@IBSCBS_gIBSCBS_gTribCompraGov_pAliqIBSMun")]
        public double IBSCBS_gIBSCBS_gTribCompraGov_pAliqIBSMun { get; set; } = 0;

        /// <summary>
        /// Valor do Tributo do IBS do Município calculado - Tag [vTribIBSMun(UB82e)]
        /// </summary>
        [JsonProperty(PropertyName = "@IBSCBS_gIBSCBS_gTribCompraGov_vTribIBSMun")]
        public double @IBSCBS_gIBSCBS_gTribCompraGov_vTribIBSMun { get; set; } = 0;

        /// <summary>
        /// Alíquota da CBS - Tag [pAliqCBS(UB82f)]
        /// </summary>
        [JsonProperty(PropertyName = "@IBSCBS_gIBSCBS_gTribCompraGov_pAliqCBS")]
        public double @IBSCBS_gIBSCBS_gTribCompraGov_pAliqCBS { get; set; } = 0;

        /// <summary>
        /// Valor do Tributo da CBS calculado - Tag [vTribCBS(UB82g)]
        /// </summary>
        [JsonProperty(PropertyName = "@IBSCBS_gIBSCBS_gTribCompraGov_vTribCBS")]
        public double @IBSCBS_gIBSCBS_gTribCompraGov_vTribCBS { get; set; } = 0;
        #endregion

        /// <summary>
        /// Quantidade tributada na monofasia - Tag [qBCMono(UB85)]
        /// </summary>
        [JsonProperty(PropertyName = "@IBSCBS_gIBSCBSMono_gMonoPadrao_qBCMono")]
        public double @IBSCBS_gIBSCBSMono_gMonoPadrao_qBCMono { get; set; } = 0;

        /// <summary>
        /// Alíquota ad rem do IBS - Tag [adRemIBS(UB86)]
        /// </summary>
        [JsonProperty(PropertyName = "@IBSCBS_gIBSCBSMono_gMonoPadrao_adRemIBS")]
        public double @IBSCBS_gIBSCBSMono_gMonoPadrao_adRemIBS { get; set; } = 0;

        /// <summary>
        /// Alíquota ad rem da CBS - Tag [adRemCBS(UB87)]
        /// </summary>
        [JsonProperty(PropertyName = "@IBSCBS_gIBSCBSMono_gMonoPadrao_adRemCBS")]
        public double @IBSCBS_gIBSCBSMono_gMonoPadrao_adRemCBS { get; set; } = 0;

        /// <summary>
        /// Valor do IBS monofásico - Tag [vIBSMono(UB88)]
        /// </summary>
        [JsonProperty(PropertyName = "@IBSCBS_gIBSCBSMono_gMonoPadrao_vIBSMono")]
        public double @IBSCBS_gIBSCBSMono_gMonoPadrao_vIBSMono { get; set; } = 0;

        /// <summary>
        /// Valor da CBS monofásica - Tag [vCBSMono(UB89)]
        /// </summary>
        [JsonProperty(PropertyName = "@IBSCBS_gIBSCBSMono_gMonoPadrao_vCBSMono")]
        public double @IBSCBS_gIBSCBSMono_gMonoPadrao_vCBSMono { get; set; } = 0;

        /// <summary>
        /// Quantidade tributada sujeita a retenção - Tag [qBCMonoReten(UB91)]
        /// </summary>
        [JsonProperty(PropertyName = "@IBSCBS_gIBSCBSMono_gMonoReten_qBCMonoReten")]
        public double @IBSCBS_gIBSCBSMono_gMonoReten_qBCMonoReten { get; set; } = 0;

        /// <summary>
        /// Alíquota ad rem do IBS sujeito a retenção - Tag [adRemIBSReten(UB92)]
        /// </summary>
        [JsonProperty(PropertyName = "@IBSCBS_gIBSCBSMono_gMonoReten_adRemIBSReten")]
        public double @IBSCBS_gIBSCBSMono_gMonoReten_adRemIBSReten { get; set; } = 0;

        /// <summary>
        /// Valor do IBS monofásico sujeito a retenção - Tag [vIBSMonoReten(UB93)]
        /// </summary>
        [JsonProperty(PropertyName = "@IBSCBS_gIBSCBSMono_gMonoReten_vIBSMonoReten")]
        public double @IBSCBS_gIBSCBSMono_gMonoReten_vIBSMonoReten { get; set; } = 0;

        /// <summary>
        /// Alíquota ad rem da CBS sujeita a retenção - Tag [adRemCBSReten(UB93a)]
        /// </summary>
        [JsonProperty(PropertyName = "@IBSCBS_gIBSCBSMono_gMonoReten_adRemCBSReten")]
        public double @IBSCBS_gIBSCBSMono_gMonoReten_adRemCBSReten { get; set; } = 0;

        /// <summary>
        /// Valor da CBS monofásica sujeita a retenção - Tag [vCBSMonoReten(UB93b)]
        /// </summary>
        [JsonProperty(PropertyName = "@IBSCBS_gIBSCBSMono_gMonoReten_vCBSMonoReten")]
        public double @IBSCBS_gIBSCBSMono_gMonoReten_vCBSMonoReten { get; set; } = 0;

        /// <summary>
        /// Quantidade tributada retida anteriormente - Tag [qBCMonoRet(UB95)]
        /// </summary>
        [JsonProperty(PropertyName = "@IBSCBS_gIBSCBSMono_gMonoRet_qBCMonoRet")]
        public double @IBSCBS_gIBSCBSMono_gMonoRet_qBCMonoRet { get; set; } = 0;

        /// <summary>
        /// Alíquota ad rem do IBS retido anteriormente - Tag [adRemIBSRet(UB96)]
        /// </summary>
        [JsonProperty(PropertyName = "@IBSCBS_gIBSCBSMono_gMonoRet_adRemIBSRet")]
        public double @IBSCBS_gIBSCBSMono_gMonoRet_adRemIBSRet { get; set; } = 0;

        /// <summary>
        /// Valor do IBS retido anteriormente - Tag [vIBSMonoRet(UB97)]
        /// </summary>
        [JsonProperty(PropertyName = "@IBSCBS_gIBSCBSMono_gMonoRet_vIBSMonoRet")]
        public double @IBSCBS_gIBSCBSMono_gMonoRet_vIBSMonoRet { get; set; } = 0;

        /// <summary>
        /// Alíquota ad rem da CBS retida anteriormente - Tag [adRemCBSRet(UB98)]
        /// </summary>
        [JsonProperty(PropertyName = "@IBSCBS_gIBSCBSMono_gMonoRet_adRemCBSRet")]
        public double @IBSCBS_gIBSCBSMono_gMonoRet_adRemCBSRet { get; set; } = 0;

        /// <summary>
        /// Valor da CBS retida anteriormente - Tag [vCBSMonoRet(UB98a)]
        /// </summary>
        [JsonProperty(PropertyName = "@IBSCBS_gIBSCBSMono_gMonoRet_vCBSMonoRet")]
        public double @IBSCBS_gIBSCBSMono_gMonoRet_vCBSMonoRet { get; set; } = 0;

        /// <summary>
        /// Percentual do diferimento do imposto monofásico - Tag [pDifIBS(UB100)]
        /// </summary>
        [JsonProperty(PropertyName = "@IBSCBS_gIBSCBSMono_gMonoDif_pDifIBS")]
        public double @IBSCBS_gIBSCBSMono_gMonoDif_pDifIBS { get; set; } = 0;

        /// <summary>
        /// Valor do IBS monofásico diferido - Tag [vIBSMonoDif(UB101)]
        /// </summary>
        [JsonProperty(PropertyName = "@IBSCBS_gIBSCBSMono_gMonoDif_vIBSMonoDif")]
        public double @IBSCBS_gIBSCBSMono_gMonoDif_vIBSMonoDif { get; set; } = 0;

        /// <summary>
        /// Percentual do diferimento do imposto monofásico - Tag [pDifCBS(UB102)]
        /// </summary>
        [JsonProperty(PropertyName = "@IBSCBS_gIBSCBSMono_gMonoDif_pDifCBS")]
        public double @IBSCBS_gIBSCBSMono_gMonoDif_pDifCBS { get; set; } = 0;

        /// <summary>
        /// Valor da CBS monofásica diferida - Tag [vCBSMonoDif(UB103)]
        /// </summary>
        [JsonProperty(PropertyName = "@IBSCBS_gIBSCBSMono_gMonoDif_vCBSMonoDif")]
        public double @IBSCBS_gIBSCBSMono_gMonoDif_vCBSMonoDif { get; set; } = 0;

        /// <summary>
        /// Total de IBS monofásico do item - Tag [vTotIBSMonoItem(UB104)]
        /// </summary>
        [JsonProperty(PropertyName = "@IBSCBS_gIBSCBSMono_vTotIBSMonoItem")]
        public double @IBSCBS_gIBSCBSMono_vTotIBSMonoItem { get; set; } = 0;

        /// <summary>
        /// Total da CBS monofásica do item - Tag [vTotCBSMonoItem(UB105)]
        /// </summary>
        [JsonProperty(PropertyName = "@IBSCBS_gIBSCBSMono_vTotCBSMonoItem")]
        public double @IBSCBS_gIBSCBSMono_vTotCBSMonoItem { get; set; } = 0;

        /// <summary>
        /// Valor do IBS a ser transferido - Tag [vIBS(UB107)]
        /// </summary>
        [JsonProperty(PropertyName = "@IBSCBS_gTransfCred_vIBS")]
        public double @IBSCBS_gTransfCred_vIBS { get; set; } = 0;

        /// <summary>
        /// Valor da CBS a ser transferida - Tag [vCBS(UB108)]
        /// </summary>
        [JsonProperty(PropertyName = "@IBSCBS_gTransfCred_vCBS")]
        public double @IBSCBS_gTransfCred_vCBS { get; set; } = 0;

        ///// <summary>
        ///// Tipo de classificação de acordo com o art. 450, § 1º, da LC 214/25 para o cálculo do crédito presumido na ZFM - Tag [tpCredPresIBSZFM(UB110)]
        ///// </summary>
        //[JsonProperty(PropertyName = "@IBSCBS_tpCredPresIBSZFM")]
        //public string @IBSCBS_tpCredPresIBSZFM { get; set; } = "";

        ///// <summary>
        ///// Valor do crédito presumido calculado sobre o saldo devedor apurado - Tag [vCredPresIBSZFM(UB111)]
        ///// </summary>
        //[JsonProperty(PropertyName = "@IBSCBS_vCredPresIBSZFM")]
        //public double @IBSCBS_vCredPresIBSZFM { get; set; } = 0;
        #endregion

        #region UB112 - gAjusteCompet - Ajuste de Competência
        /// <summary>
        /// Ano e mês referência do período de apuração (AAAA-MM) - Tag [competApur(UB113)]
        /// </summary>
        [JsonProperty(PropertyName = "@IBSCBS_gAjusteCompet_competApur")]
        public string @IBSCBS_gAjusteCompet_competApur { get; set; } = "";

        /// <summary>
        /// Valor do IBS - Tag [vIBS(UB114)]
        /// </summary>
        [JsonProperty(PropertyName = "@IBSCBS_gAjusteCompet_vIBS")]
        public double @IBSCBS_gAjusteCompet_vIBS { get; set; } = 0;

        /// <summary>
        /// Valor do CBS - Tag [vCBS(UB115)]
        /// </summary>
        [JsonProperty(PropertyName = "@IBSCBS_gAjusteCompet_vCBS")]
        public double @IBSCBS_gAjusteCompet_vCBS { get; set; } = 0;
        #endregion

        #region gEstornoCred - Estorno de Crédito
        /// <summary>
        /// Valor do IBS a ser estornado - Tag [vIBSEstCred(UB117)]
        /// </summary>
        [JsonProperty(PropertyName = "@IBSCBS_gEstornoCred_vIBSEstCred")]
        public double @IBSCBS_gEstornoCred_vIBSEstCred { get; set; } = 0;

        /// <summary>
        /// Valor da CBS a ser estornado - Tag [vCBSEstCred(UB118)]
        /// </summary>
        [JsonProperty(PropertyName = "@IBSCBS_gEstornoCred_vCBSEstCred")]
        public double @IBSCBS_gEstornoCred_vCBSEstCred { get; set; } = 0;
        #endregion

        #region gCredPresOper - Crédito Presumido da Operação
        /// <summary>
        /// Valor da Base de Cálculo do Crédito Presumido da Operação - Tag [vBCCredPres(UB121)]
        /// </summary>
        [JsonProperty(PropertyName = "@IBSCBS_gCredPresOper_vBCCredPres")]
        public double @IBSCBS_gCredPresOper_vBCCredPres { get; set; } = 0;

        /// <summary> 
        /// Valor da Base de Cálculo do Crédito Presumido da Operação - Tag [cCredPres(UB122)] 
        /// <para></para>
        /// 
        /// <para>Utilizar tabela cCredPres (Anexo IV). Exemplos: 1 - Aquisição de Produtor Rural não contribuinte:</para>
        /// <para>2 - Tomador de serviço de transporte de TAC PF não contrib.</para>
        /// <para>3 - Aquisição de pessoa física com destino a reciclagem.</para>
        /// <para>4 - Aquisição de bens móveis de PF não contrib. para revenda (veículos / brechó).</para>
        /// <para>5 - Regime opcional para cooperativa.</para>
        /// </summary>
        [JsonProperty(PropertyName = "@IBSCBS_gCredPresOper_cCredPres")]
        public string @IBSCBS_gCredPresOper_cCredPres { get; set; } = "";

        #region gIBSCredPres - Grupo de Informações do Crédito Presumido referente ao IBS
        /// <summary>
        /// Percentual do Crédito Presumido - Tag [pCredPres(UB124)]
        /// </summary>
        [JsonProperty(PropertyName = "@IBSCBS_gCredPresOper_gIBSCredPres_pCredPres")]
        public double @IBSCBS_gCredPresOper_gIBSCredPres_pCredPres { get; set; } = 0;

        /// <summary>
        /// Valor do Crédito Presumido - Tag [vCredPres(UB125)]
        /// </summary>
        [JsonProperty(PropertyName = "@IBSCBS_gCredPresOper_gIBSCredPres_vCredPres")]
        public double @IBSCBS_gCredPresOper_gIBSCredPres_vCredPres { get; set; } = 0;

        /// <summary>
        /// Valor do Crédito Presumido Condição Suspensiva, preencher apenas para cCredPres que possui indicação de Condição Suspensiva. - Tag [vCredPresCondSus(UB126)]
        /// </summary>
        [JsonProperty(PropertyName = "@IBSCBS_gCredPresOper_gIBSCredPres_vCredPresCondSus")]
        public double @IBSCBS_gCredPresOper_gIBSCredPres_vCredPresCondSus { get; set; } = 0;
        #endregion

        #region gCBSCredPres - Grupo de Informações do Crédito Presumido referente a CBS
        /// <summary>
        /// Percentual do Crédito Presumido - Tag [pCredPres(UB128)]
        /// </summary>
        [JsonProperty(PropertyName = "@IBSCBS_gCredPresOper_gCBSCredPres_pCredPres")]
        public double @IBSCBS_gCredPresOper_gCBSCredPres_pCredPres { get; set; } = 0;

        /// <summary>
        /// Valor do Crédito Presumido - Tag [vCredPres(UB129)]
        /// </summary>
        [JsonProperty(PropertyName = "@IBSCBS_gCredPresOper_gCBSCredPres_vCredPres")]
        public double @IBSCBS_gCredPresOper_gCBSCredPres_vCredPres { get; set; } = 0;

        /// <summary>
        /// Valor do Crédito Presumido Condição Suspensiva, preencher apenas para cCredPres que possui indicação de Condição Suspensiva. - Tag [vCredPresCondSus(UB130)]
        /// </summary>
        [JsonProperty(PropertyName = "@IBSCBS_gCredPresOper_gCBSCredPres_vCredPresCondSus")]
        public double @IBSCBS_gCredPresOper_gCBSCredPres_vCredPresCondSus { get; set; } = 0;
        #endregion

        #region UB131 gCredPresIBSZFM - Grupo para apropriação de crédito presumido de IBS sobre o saldo devedor na ZFM (art. 450, § 1º, LC 214/25)
        /// <summary>
        /// Ano e mês referência do período de apuração (AAAA-MM) - Tag [competApur(UB132)]
        /// </summary>
        [JsonProperty(PropertyName = "@IBSCBS_gCredPresIBSZFM_competApur")]
        public double @IBSCBS_gCredPresIBSZFM_competApur { get; set; } = 0;

        /// <summary>
        /// Tipo de classificação de acordo com o art. 450, § 1º, da LC 214/25 para o cálculo do crédito presumido na ZFM - Tag [tpCredPresIBSZFM(UB133)]
        /// 
        /// <para>Classificação conforme percentuais definidos no art. 450, § 1º, da LC 214/25 para o cálculo do crédito presumido:</para> 
        /// <para>0 - Sem Crédito Presumido</para> 
        /// <para>1 - Bens de consumo final (55%)</para> 
        /// <para>2 - Bens de capital (75%)</para> 
        /// <para>3 - Bens intermediários (90,25%)</para> 
        /// <para>4 - Bens de informática e outros definidos em legislação (100%)</para> 
        /// </summary>
        [JsonProperty(PropertyName = "@IBSCBS_gCredPresIBSZFM_tpCredPresIBSZFM")]
        public string @IBSCBS_gCredPresIBSZFM_tpCredPresIBSZFM { get; set; } = "";

        /// <summary>
        /// Valor do crédito presumido calculado sobre o saldo devedor apurado - Tag [vCredPresIBSZFM(UB134)]
        /// </summary>
        [JsonProperty(PropertyName = "@IBSCBS_gCredPresIBSZFM_vCredPresIBSZFM")]
        public double @IBSCBS_gCredPresIBSZFM_vCredPresIBSZFM { get; set; } = 0;
        #endregion

        #endregion

        #endregion

        #region Variáveis do ISSQN
        /// <summary> 
        /// Valor da Base de Cálculo do ISSQN
        /// </summary>
        [JsonProperty(PropertyName = "@ISSQN_vBC")]
        public double @ISSQN_vBC { get; set; }

        /// <summary> 
        /// Alíquota do ISSQN
        /// </summary>
        [JsonProperty(PropertyName = "@ISSQN_vAliq")]
        public double @ISSQN_vAliq { get; set; }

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
        public double @ISSQN_vDeducao { get; set; }

        /// <summary> 
        /// Valor outras retenções
        /// </summary>
        [JsonProperty(PropertyName = "@ISSQN_vOutro")]
        public double @ISSQN_vOutro { get; set; }

        /// <summary> 
        /// Valor desconto incondicionado
        /// </summary>
        [JsonProperty(PropertyName = "@ISSQN_vDescIncond")]
        public double @ISSQN_vDescIncond { get; set; }

        /// <summary> 
        /// Valor desconto condicionado
        /// </summary>
        [JsonProperty(PropertyName = "@ISSQN_vDescCond")]
        public double @ISSQN_vDescCond { get; set; }

        /// <summary> 
        /// Valor retenção ISS
        /// </summary>
        [JsonProperty(PropertyName = "@ISSQN_vISSRet")]
        public double @ISSQN_vISSRet { get; set; }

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
        public double @vTotTrib { get; set; }
    }
}