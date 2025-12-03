using api.mstiTAX.SDK.csharp.ViewModels;
using api.mstiTAX.SDK.csharp.ViewModels.NFSe;
using System.Threading.Tasks;

namespace api.mstiTAX.SDK.csharp.Interfaces
{
    public interface INFSeImpostosServices
    {
        /// <summary>
        /// Efetua cálculo de impostos da NFS-e.
        /// </summary>
        /// <param name="operacaoComercial"></param>
        /// <returns></returns>
        Task<TaxResultVM<AplicarRegrasFiscaisNFSeRespostaVM>> CalcularImpostos(OperacaoComercialNFSeVM operacaoComercial);
    }
}