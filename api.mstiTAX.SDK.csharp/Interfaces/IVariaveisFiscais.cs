using api.mstiTAX.SDK.csharp.ViewModels;
using api.mstiTAX.SDK.csharp.ViewModels.Shared;
using System.Threading.Tasks;

namespace api.mstiTAX.SDK.csharp.Interfaces
{
    public interface IVariaveisFiscaisServices
    {
        /// <summary>
        /// Variáveis fiscais que podem ser utilizadas nas fórmulas ou expressões das regras tributárias
        /// </summary>
        Task<TaxResultVM<VariaveisFiscaisVM>> ObterVariaveisFiscais();
    }
}