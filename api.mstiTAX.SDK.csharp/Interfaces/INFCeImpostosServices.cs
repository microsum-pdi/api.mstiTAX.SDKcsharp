using api.mstiTAX.SDK.csharp.ViewModels;
using api.mstiTAX.SDK.csharp.ViewModels.Shared;
using System.Threading.Tasks;

namespace api.mstiTAX.SDK.csharp.Interfaces
{
    public interface INFCeImpostosServices
    {
        /// <summary>
        /// Efetua os cálculos dos impostos da NFC-e.
        /// </summary>
        /// <param name="operacaoComercial"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        Task<TaxResultVM<AplicarRegrasFiscaisRespostaVM>> CalcularImpostos(OperacaoComercialVM operacaoComercial);
    }
}
