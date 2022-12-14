namespace api.mstiTAX.SDK.csharp.ViewModels.Shared
{
    public class OperacaoComercialVM
    {
        public CenarioFiscalOperacaoComercialVM CenarioFiscal { get; set; }

        public List<ItemComercialVM> Itens { get; set; }
    }
}
