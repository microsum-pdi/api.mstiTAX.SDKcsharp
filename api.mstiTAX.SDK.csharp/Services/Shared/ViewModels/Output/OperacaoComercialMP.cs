using MessagePack;

namespace api.mstiTAX.SDK.csharp.Services.Shared.ViewModels.Output
{
    [MessagePackObject]
    public class OperacaoComercialMP
    {
        [Key(0)]
        public CenarioFiscalMP CenarioFiscal { get; set; }

        [Key(1)]
        public List<ItemComercialMP> Itens { get; set; }
    }


    [MessagePackObject]
    public class ItemComercialMP
    {

        [Key(0)]
        public int Item { get; set; }

        [Key(1)]
        public string Codigo { get; set; }

        [Key(2)]
        public int Origem { get; set; }

        [Key(3)]
        public string NCM { get; set; }

        [Key(4)]
        public decimal Quantidade { get; set; }

        [Key(5)]
        public decimal ValorUnitario { get; set; }

        [Key(6)]
        public decimal Seguro { get; set; }

        [Key(7)]
        public decimal Frete { get; set; }

        [Key(8)]
        public decimal Despesas { get; set; }

        [Key(9)]
        public decimal DespesasAduaneiras { get; set; }

        [Key(10)]
        public string CNPJProdutor { get; set; }

        [Key(11)]
        public string CodigoSeloIPI { get; set; }

        [Key(12)]
        public string QuantidadeSeloIPI { get; set; }

        [Key(13)]
        public decimal Desconto { get; set; }

        [Key(14)]
        public decimal Pauta { get; set; }

        [Key(15)]
        public decimal FCP { get; set; }

        [Key(16)]
        public List<CampoAdicionalMP> CamposAdicionais { get; set; }
    }

}
