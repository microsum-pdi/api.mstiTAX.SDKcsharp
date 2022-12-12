namespace api.mstiTAX.SDK.csharp.Services.Shared.ViewModels.Input
{
    public class OperacaoComercialVM
    {
        public CenarioFiscalOperacaoComercialVM CenarioFiscal { get; set; }

        public List<ItemComercialVM> Itens { get; set; }
    }
}
