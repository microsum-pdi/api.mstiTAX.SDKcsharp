using api.mstiTAX.SDK.csharp.Extensions;
using api.mstiTAX.SDK.csharp.Resources;
using api.mstiTAX.SDK.csharp.ViewModels.Notifications;
using Newtonsoft.Json;
using System.Runtime.InteropServices;

namespace api.mstiTAX.SDK.csharp.ViewModels.Shared
{
    [ComVisible(true)]
    [ClassInterface(ClassInterfaceType.AutoDual)]
    [AutoGuid]
    public class ItemComercialVM : TaxNotificavel
    {
        public ItemComercialVM(
            int Item,
            string Codigo,
            int Origem,
            string NCM,
            string ANP,
            string CEST,
            decimal Quantidade,
            decimal ValorUnitario,
            decimal Seguro,
            decimal Frete,
            decimal Despesas,
            decimal DespesasAduaneiras,
            string CNPJProdutor,
            string CodigoSeloIPI,
            string QuantidadeSeloIPI,
            decimal Desconto,
            decimal Pauta,
            CampoAdicionalVM[] CamposAdicionais
            )
        {
            this.Item = Item;
            this.Codigo = Codigo;
            this.Origem = Origem;
            this.NCM = NCM;
            this.ANP = ANP;
            this.CEST = CEST;
            this.Quantidade = Quantidade;
            this.ValorUnitario = ValorUnitario;
            this.Seguro = Seguro;
            this.Frete = Frete;
            this.Despesas = Despesas;
            this.DespesasAduaneiras = DespesasAduaneiras;
            this.CNPJProdutor = CNPJProdutor;
            this.CodigoSeloIPI = CodigoSeloIPI;
            this.QuantidadeSeloIPI = QuantidadeSeloIPI;
            this.Desconto = Desconto;
            this.Pauta = Pauta;
            this.CamposAdicionais = CamposAdicionais;

            //Adiciona os campos adicionais na lista de itens validáveis
            for (int i = 0; i < CamposAdicionais?.Length; i++)
            {
                AddNotifications(CamposAdicionais[i]);
            }

            ExecutaValidacoes();
        }

        private void ExecutaValidacoes()
        {
            if (Item < 0)
            {
                AddNotification("ItemComercial[" + Item + "].Item (" + Item + ")", TaxResources.ItemComercialNumeroItemPreenchidoIncorretamente);
            }

            if (string.IsNullOrEmpty(Codigo))
            {
                AddNotification("ItemComercial[" + Item + "].Codigo (" + Codigo + ")", TaxResources.ItemComercialCodigoPreenchidoIncorretamente);
            }

            if (!Origem.ToString().ContainedInList(false, "0", "1", "2", "3", "4", "5", "6", "7", "8"))
            {
                AddNotification("ItemComercial[" + Item + "].Origem (" + Origem + ")", TaxResources.ItemComercialOrigemPreenchidoIncorretamente);
            }

            if (!string.IsNullOrEmpty(NCM) && (NCM.Length != 8 || !NCM.IsNumeric()))
            {
                AddNotification("ItemComercial[" + Item + "].NCM (" + NCM + ")", TaxResources.ItemComercialNCMPreenchidoIncorretamente);
            }

            if (Quantidade < 0)
            {
                AddNotification("ItemComercial[" + Item + "].Quantidade (" + Quantidade + ")", TaxResources.ItemComercialQuantidadePreenchidaIncorretamente);
            }

            if (ValorUnitario < 0)
            {
                AddNotification("ItemComercial[" + Item + "].ValorUnitario (" + ValorUnitario + ")", TaxResources.ItemComercialValorUnitarioPreenchidoIncorretamente);
            }

            if (Seguro < 0)
            {
                AddNotification("ItemComercial[" + Item + "].Seguro (" + Seguro + ")", TaxResources.ItemComercialSeguroPreenchidoIncorretamente);
            }

            if (Frete < 0)
            {
                AddNotification("ItemComercial[" + Item + "].Frete (" + Frete + ")", TaxResources.ItemComercialFretePreenchidoIncorretamente);
            }

            if (Despesas < 0)
            {
                AddNotification("ItemComercial[" + Item + "].Despesas (" + Despesas + ")", TaxResources.ItemComercialDespesasPreenchidoIncorretamente);
            }

            if (DespesasAduaneiras < 0)
            {
                AddNotification("ItemComercial[" + Item + "].DespesasAduaneiras (" + DespesasAduaneiras + ")", TaxResources.ItemComercialDespesasAduaneirasPreenchidoIncorretamente);
            }

            if (Desconto < 0)
            {
                AddNotification("ItemComercial[" + Item + "].Desconto (" + Desconto + ")", TaxResources.ItemComercialDescontoPreenchidoIncorretamente);
            }
        }

        public void AtualizaValorUnitario(decimal valorUnitario)
        {
            ValorUnitario = valorUnitario;
            ExecutaValidacoes();
        }

        /// <summary>
        /// Número sequencial do item comercial
        /// </summary>
        [JsonProperty(Order = 1)]
        public int Item { get; private set; }

        /// <summary>
        /// Código do item comercial
        /// </summary>
        [JsonProperty(Order = 2)]
        public string Codigo { get; private set; }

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
        public int Origem { get; private set; }

        /// <summary>
        /// NCM - Nomenclatura Comum no Mercosul
        /// </summary>
        [JsonProperty(Order = 4)]
        public string NCM { get; private set; }

        /// <summary>
        /// ANP - Código do produto na Agência Nacional de Petróleo
        /// </summary>
        [JsonProperty(Order = 5)]
        public string ANP { get; private set; }

        /// <summary>
        /// CEST - Código Especificador de Substituição Tributária
        /// </summary>
        [JsonProperty(Order = 6)]
        public string CEST { get; private set; }

        /// <summary>
        /// Quantidade do item na operação comercial (XML NF-e - qTrib e qCom)
        /// </summary>
        [JsonProperty(Order = 7)]
        public decimal Quantidade { get; private set; }

        /// <summary>
        /// Valor unitário do item (XML NF-e - vUnTrib)
        /// </summary>
        [JsonProperty(Order = 8)]
        public decimal ValorUnitario { get; private set; }

        /// <summary>
        /// Valor do seguro atribuido ao item comercial (XML NF-e - vSeg)
        /// </summary>
        [JsonProperty(Order = 9)]
        public decimal Seguro { get; private set; }

        /// <summary>
        /// Valor do frete atribuido ao item comercial (XML NF-e - vFrete)
        /// </summary>
        [JsonProperty(Order = 10)]
        public decimal Frete { get; private set; }

        /// <summary>
        /// Valor das outras despesas acessórias atribuidas ao item comercial (XML NF-e - vOutro)
        /// </summary>
        [JsonProperty(Order = 11)]
        public decimal Despesas { get; private set; }

        /// <summary>
        /// Valor das despesas aduaneiras (XML NF-e - vDespAdu)
        /// </summary>
        [JsonProperty(Order = 12)]
        public decimal DespesasAduaneiras { get; private set; }

        /// <summary>
        /// CNPJ do produtor da mercadoria, quando diferente do emitente. Somente para os casos de exportação direta ou indireta (XML NF-e - CNPJProd)
        /// </summary>
        [JsonProperty(Order = 13)]
        public string CNPJProdutor { get; private set; }

        /// <summary>
        /// Código do selo de controle do IPI (XML NF-e - cSelo)
        /// </summary>
        [JsonProperty(Order = 14)]
        public string CodigoSeloIPI { get; private set; }

        /// <summary>
        /// Quantidade de selo de controle do IPI (XML NF-e - qSelo)
        /// </summary>
        [JsonProperty(Order = 15)]
        public string QuantidadeSeloIPI { get; private set; }

        /// <summary> 
        /// Valor do desconto, concedido ao item (XML NF-e - vDesc)
        /// 
        /// <para>Atenção: Este é o valor de desconto concedido à cada unidade do item. Não se trata do desconto total do item.</para> 
        /// </summary> 
        [JsonProperty(Order = 16)]
        public decimal Desconto { get; private set; }

        /// <summary> 
        /// Pauta Fiscal
        /// 
        /// <para>As Secretarias de Fazenda podem utilizar a Pauta Fiscal de maneira ampla em relação às obrigações tributárias. </para> 
        /// <para>Como exemplo, podemos citar as seguintes hipóteses: existem os preços pré-fixados para o cálculo do ICMS de produtos agropecuários e o correspondente preenchimento das notas avulsas de produtor rural.</para> 
        /// </summary> 
        [JsonProperty(Order = 17)]
        public decimal Pauta { get; private set; }

        /// <summary> 
        /// Percentual relativo ao fundo de combate à pobreza
        /// </summary> 
        [JsonProperty(Order = 18)]
        public decimal FCP { get; private set; }

        /// <summary>
        /// Campos adicionais do item comercial, para os quais, poderão ser criadas regras 
        /// </summary>
        [JsonProperty(Order = 9)]
        public CampoAdicionalVM[] CamposAdicionais { get; private set; }
    }
}