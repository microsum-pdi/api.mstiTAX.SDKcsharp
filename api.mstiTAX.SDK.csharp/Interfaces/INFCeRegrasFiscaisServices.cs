using api.mstiTAX.SDK.csharp.ViewModels;
using api.mstiTAX.SDK.csharp.ViewModels.Shared;


namespace api.mstiTAX.SDK.csharp.Interfaces
{
    public interface INFCeRegrasFiscaisServices : IImposto<RegraFiscalVM>
    {
        public Task<ResultVM<string>> IncluirRegrasPadroes();


        public Task<ResultVM<string>> ExcluirRegrasPadroes();
    }
}
