using api.mstiTAX.SDK.csharp.ViewModels;
using api.mstiTAX.SDK.csharp.ViewModels.Config;
using api.mstiTAX.SDK.csharp.ViewModels.Shared;

namespace api.mstiTAX.SDK.csharp.Interfaces
{
    public interface INFCeImpostosServices
    {
        public Task<ResultVM<AplicarRegrasFiscaisRespostaVM>> CalcularImpostos(OperacaoComercialVM operacaoComercial);
    }
}
