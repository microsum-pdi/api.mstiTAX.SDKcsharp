using api.mstiTAX.SDK.csharp.Enums;
using Newtonsoft.Json;

namespace api.mstiTAX.SDK.csharp.ViewModels.Shared
{
    public class RegraFiscalFiltroVM : FiltroGenerico
    {
        public RegraFiscalFiltroVM()
        {
            CenarioFiscal = new();
            ItemFiscal = new();
            Manipulador = new();
        }

        /// <summary>
        /// Indica que esta é uma regra padrão, definida pela Microsum
        /// <para>Sim/Não</para> 
        /// </summary>        
        [JsonProperty(Order = 4)]
        public string? Padrao { get; set; } = "";

        [JsonProperty(Order = 5)]
        public TaxETipoRegra? Tipo { get; set; }

        /// <summary>
        /// Indica se a regra está ativa ou inativa
        /// Regras padrões, definidas pela Microsum, poderão ser inativadas pelo usuário comum
        /// <para>Sim/Não</para> 
        /// </summary>
        [JsonProperty(Order = 6)]
        public string? Ativa { get; set; } = "";

        /// <summary>
        /// Texto que descreve a regra
        /// </summary>
        [JsonProperty(Order = 7)]
        public string? Descricao { get; set; } = "";

        /// <summary>
        /// Embasamento legal para aplicação da regra
        /// </summary>
        [JsonProperty(Order = 8)]
        public string? EmbasamentoLegal { get; set; } = "";

        /// <summary>
        /// Data de início de validade da regra. Apartir de qual data ela passará a ser processada
        /// </summary>

        [JsonProperty(Order = 9)]
        public DateTime? VigenciaInicio { get; set; }

        /// <summary>
        /// Data final da validade da regra. Define até que data ela será processada
        /// </summary>
        [JsonProperty(Order = 10)]
        public DateTime? VigenciaFim { get; set; }

        /// <summary>
        /// Cenário fiscal, para aplicação da regra
        /// </summary>
        [JsonProperty(Order = 11)]
        public CenarioFiscalRegraFiltroVM? CenarioFiscal { get; set; }

        /// <summary>
        /// Item fiscal, para o qual a regra deverá ser aplicada (opcional)
        /// </summary>

        [JsonProperty(Order = 12)]
        public ItemFiscalRegraFiltroVM? ItemFiscal { get; set; }

        [JsonProperty(Order = 13)]
        public ManipuladorFiltroVM? Manipulador { get; set; }

        /// <summary>
        /// Regra à ser evitada
        /// </summary>
        public string EvitarRegra { get; set; } = "";
    }

    public class ManipuladorFiltroVM
    {
        /// <summary>
        /// Caminho do nó do JSON a ser modificado
        /// </summary>
        [JsonProperty(Order = 0)]
        public string? Campo { get; set; } = "";

        /// <summary> 
        /// Valor a ser aplicado no nó do JSON 
        /// <para></para> 
        /// <para>Podem ser enviados valores nos seguintes formatos:</para> 
        /// <para></para> 
        /// <para>Ex. 1: Valor(abc)</para> 
        /// <para>       O valor 'abc' será aplicado, ao processar o manipulador</para> 
        /// <para></para> 
        /// <para>Ex. 2: Funcao(Emitente.pCredSN)</para> 
        /// <para>       O valor do campo 'Emitente.pCredSN' da operação comercial, será aplicado, ao processar o manipulador</para> 
        /// <para></para> 
        /// <para>Ex. 3: Formula(MSTI-Cálculo Crédito Simples Nacional)</para> 
        /// <para>       A fórmula de nome 'MSTI-Cálculo Crédito Simples Nacional' será utilizada para obter o valor a ser aplicado no manipulador</para> 
        /// <para></para> 
        /// </summary> 
        [JsonProperty(Order = 1)]
        public string? Valor { get; set; } = "";
    }

    public class CenarioFiscalRegraFiltroVM
    {
        public CenarioFiscalRegraFiltroVM()
        {
            Emitente = new();
            Destinatario = new();
        }

        /// <summary> 
        /// Finalidade de emissão da NF-e
        /// 
        /// <para>1 - NF-e normal</para> 
        /// <para>2 - NF-e complementar</para> 
        /// <para>3 - NF-e de ajuste</para> 
        /// <para>4 - Devolução de mercadoria</para> 
        /// </summary> 
        [JsonProperty(Order = 0)]
        public int? FinNFe { get; set; }

        /// <summary> 
        /// Tipo de destinação das mercadorias
        /// 
        /// <para>1 - Comercio</para> 
        /// <para>2 - Consumo</para> 
        /// </summary> 
        [JsonProperty(Order = 1)]
        public int? Destinacao { get; set; }

        /// <summary> 
        /// Local de destinação das mercadorias (idDest)
        /// 
        /// <para>1 - Interna</para> 
        /// <para>2 - Interestadual</para> 
        /// <para>3 - Internacional</para> 
        /// </summary> 
        [JsonProperty(Order = 2)]
        public int? LocalDestinacao { get; set; }

        /// <summary> 
        /// Tipo de Operação
        /// 
        /// <para>0 - Entrada</para> 
        /// <para>1 - Saída</para> 
        /// </summary> 
        [JsonProperty(Order = 3)]
        public int? Operacao { get; set; }

        /// <summary>
        /// Indica se é uma importação ou uma devolução de importação
        /// 
        /// <para>Ativa as regras de cálculo do Imposto de Importação</para> 
        /// <para>Sim/Não</para> 
        /// </summary>
        [JsonProperty(Order = 4)]
        public string OperacaoInternacional { get; set; } = "";

        /// <summary> 
        /// Natureza da operação
        /// </summary> 
        [JsonProperty(Order = 5)]
        public string NaturezaDaOperacao { get; set; } = "";

        [JsonProperty(Order = 6)]
        public EntidadeComercialFiltroVM? Emitente { get; set; }

        [JsonProperty(Order = 7)]
        public EntidadeComercialFiltroVM? Destinatario { get; set; }
    }

    public class EntidadeComercialFiltroVM
    {
        [JsonProperty(Order = 0)]
        public TaxEUF? UF { get; set; }

        /// <summary> 
        /// Contribuinte do ICMS
        /// 
        /// <para>Sim/Não</para> 
        /// </summary> 
        [JsonProperty(Order = 1)]
        public string? ContribuinteICMS { get; set; } = "";

        /// <summary> 
        /// Código de Regime Tributário
        /// 
        /// <para>1 - Simples Nacional</para> 
        /// <para>2 - Simples Nacional, excesso sublimite de receita bruta</para> 
        /// <para>3 - Regime Normal</para> 
        /// </summary> 
        [JsonProperty(Order = 2)]
        public int? RegimeTributario { get; set; }

        /// <summary> 
        /// Lucro Real ou Presumido Cumulativo
        /// 
        /// <para>Indica que a empresa é optante do "Lucro Real ou Presumido Cumulativo"</para> 
        /// <para>Utilizado no cálculo do PIS e da COFINS</para> 
        /// <para>Sim/Não</para> 
        /// </summary> 
        [JsonProperty(Order = 3)]
        public string? LucroRealCumulativo { get; set; } = "";

        /// <summary> 
        /// Lucro Real Não Cumulativo
        /// 
        /// <para>Indica que a empresa é optante do "Lucro Real Não Cumulativo"</para> 
        /// <para>Utilizado no cálculo do PIS e da COFINS</para> 
        /// <para>Sim/Não</para> 
        /// </summary> 
        [JsonProperty(Order = 4)]
        public string? LucroRealNaoCumulativo { get; set; } = "";

        /// <summary> 
        /// Contribuinte industrial ou equiparado
        /// 
        /// <para>Ativa o cálculo do IPI</para> 
        /// <para>Sim/Não</para> 
        /// </summary> 
        [JsonProperty(Order = 5)]
        public string? IndustrialOuEquiparado { get; set; } = "";

        /// <summary> 
        /// Indicador da IE do Destinatário
        /// 
        /// <para>1 - Contribuinte ICMS</para> 
        /// <para>2 - Contribuinte isento de Inscrição no cadastro de Contribuintes do ICMS</para> 
        /// <para>9 - Não Contribuinte, que pode ou não possuir Inscrição Estadual no Cadastro de Contribuintes do ICMS</para> 
        /// </summary> 
        [JsonProperty(Order = 6)]
        public int? IndIEDest { get; set; }
    }

    public class ItemFiscalRegraFiltroVM
    {
        /// <summary>
        /// NCM - Nomenclatura Comum no Mercosul
        /// </summary>
        [JsonProperty(Order = 0)]
        public string? NCM { get; set; } = "";

        /// <summary>
        /// ANP - Código do produto na Agência Nacional de Petróleo
        /// </summary>
        [JsonProperty(Order = 1)]
        public string? ANP { get; set; } = "";
    }
}