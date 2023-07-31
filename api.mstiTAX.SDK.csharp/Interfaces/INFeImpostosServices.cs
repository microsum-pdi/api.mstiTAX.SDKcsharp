using api.mstiTAX.SDK.csharp.ViewModels;
using api.mstiTAX.SDK.csharp.ViewModels.Shared;

namespace api.mstiTAX.SDK.csharp.Interfaces.NFe
{
    public interface INFeImpostosServices
    {
        /// <summary>
        /// Efetua cálculo de impostos da NF-e.
        /// </summary>
        /// <param name="operacaoComercial"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public Task<TaxResultVM<AplicarRegrasFiscaisRespostaVM>> CalcularImpostos(OperacaoComercialVM operacaoComercial);
    }
}
