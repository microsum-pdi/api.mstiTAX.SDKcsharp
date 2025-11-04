using Newtonsoft.Json;
using System.Runtime.InteropServices;

namespace api.mstiTAX.SDK.csharp.ViewModels.Shared
{
    [ComVisible(true)]
    [ClassInterface(ClassInterfaceType.AutoDual)]
    [AutoGuid]
    public class ItemComercialVM
    {
        public void AtualizaValorUnitario(double valorUnitario)
        {
            ValorUnitario = valorUnitario;
            // ExecutaValidacoes();
        }

        /// <summary>
        /// Número sequencial do item comercial
        /// </summary>
        [JsonProperty(Order = 1)]
        public int Item { get; set; }

        /// <summary>
        /// Código do item comercial
        /// </summary>
        [JsonProperty(Order = 2)]
        public string Codigo { get; set; }

        /// <summary> 
        /// Origem da mercadoria
        /// 
        /// <para>0 - Nacional, exceto as indicadas nos códigos 3, 4, 5 e 8</para> 
        /// <para>1 - Estrangeira - Importação direta, exceto a indicada no código 6</para> 
        /// <para>2 - Estrangeira - Adquirida no mercado interno, exceto a indicada no código 7</para> 
        /// <para>3 - Nacional, mercadoria ou bem com Conteúdo de Importação superior a 40% e inferior ou igual a 70%</para> 
        /// <para>4 - Nacional, cuja produção tenha sido feita em conformidade com os processos produtivos básicos de que tratam as legislações citadas nos Ajustes</para> 
        /// <para>5 - Nacional, mercadoria ou bem com Conteúdo de Importação inferior ou igual a 40%</para> 
        /// <para>6 - Estrangeira - Importação direta, sem similar nacional, constante em lista da CAMEX e gás natural</para> 
        /// <para>7 - Estrangeira - Adquirida no mercado interno, sem similar nacional, constante lista CAMEX e gás natural</para> 
        /// <para>8 - Nacional, mercadoria ou bem com Conteúdo de Importação superior a 70%</para> 
        /// </summary> 
        [JsonProperty(Order = 3)]
        public int Origem { get; set; }

        /// <summary>
        /// NCM - Nomenclatura Comum no Mercosul
        /// </summary>
        [JsonProperty(Order = 4)]
        public string NCM { get; set; }

        /// <summary>
        /// ANP - Código do produto na Agência Nacional de Petróleo
        /// </summary>
        [JsonProperty(Order = 5)]
        public string ANP { get; set; }

        /// <summary>
        /// CEST - Código Especificador de Substituição Tributária
        /// </summary>
        [JsonProperty(Order = 6)]
        public string CEST { get; set; }

        /// <summary>
        /// Quantidade do item na operação comercial (XML NF-e - qTrib e qCom)
        /// </summary>
        [JsonProperty(Order = 7)]
        public double Quantidade { get; set; }

        /// <summary>
        /// Valor unitário do item (XML NF-e - vUnTrib) - Valor bruto, sem desconto
        /// </summary>
        [JsonProperty(Order = 8)]
        public double ValorUnitario { get; set; }

        /// <summary>
        /// Valor do seguro atribuido ao item comercial (XML NF-e - vSeg) - Valor total do seguro do item
        /// </summary>
        [JsonProperty(Order = 9)]
        public double Seguro { get; set; }

        /// <summary>
        /// Valor do frete atribuido ao item comercial (XML NF-e - vFrete) - Valor total do frete do item
        /// </summary>
        [JsonProperty(Order = 10)]
        public double Frete { get; set; }

        /// <summary>
        /// Valor das outras despesas acessórias atribuidas ao item comercial (XML NF-e - vOutro) -  Valor total das despesas do item
        /// </summary>
        [JsonProperty(Order = 11)]
        public double Despesas { get; set; }

        /// <summary>
        /// Valor das despesas aduaneiras (XML NF-e - vDespAdu)
        /// </summary>
        [JsonProperty(Order = 12)]
        public double DespesasAduaneiras { get; set; }

        /// <summary>
        /// CNPJ do produtor da mercadoria, quando diferente do emitente. Somente para os casos de exportação direta ou indireta (XML NF-e - CNPJProd)
        /// </summary>
        [JsonProperty(Order = 13)]
        public string CNPJProdutor { get; set; }

        /// <summary>
        /// Código do selo de controle do IPI (XML NF-e - cSelo)
        /// </summary>
        [JsonProperty(Order = 14)]
        public string CodigoSeloIPI { get; set; }

        /// <summary>
        /// Quantidade de selo de controle do IPI (XML NF-e - qSelo)
        /// </summary>
        [JsonProperty(Order = 15)]
        public string QuantidadeSeloIPI { get; set; }

        /// <summary> 
        /// Valor do desconto, concedido ao item (XML NF-e - vDesc)
        /// 
        /// <para>Atenção: Este é o valor de desconto concedido à cada unidade do item. Não se trata do desconto total do item.</para> 
        /// </summary> 
        [JsonProperty(Order = 16)]
        public double Desconto { get; set; }

        /// <summary> 
        /// Pauta Fiscal
        /// 
        /// <para>As Secretarias de Fazenda podem utilizar a Pauta Fiscal de maneira ampla em relação às obrigações tributárias. </para> 
        /// <para>Como exemplo, podemos citar as seguintes hipóteses: existem os preços pré-fixados para o cálculo do ICMS de produtos agropecuários e o correspondente preenchimento das notas avulsas de produtor rural.</para> 
        /// </summary> 
        [JsonProperty(Order = 17)]
        public double Pauta { get; set; }

        /// <summary> 
        /// Percentual relativo ao fundo de combate à pobreza
        /// </summary> 
        [JsonProperty(Order = 18)]
        public double FCP { get; set; }

        /// <summary>
        /// Campos adicionais do item comercial, para os quais, poderão ser criadas regras 
        /// </summary>
        [JsonProperty(Order = 19)]
        public CampoAdicionalVM[] CamposAdicionais { get; set; }
    }
}