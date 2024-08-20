using api.mstiTAX.SDK.csharp.ViewModels;
using System.Threading.Tasks;

namespace api.mstiTAX.SDK.csharp.Interfaces
{
    public interface IHealthCheckServices
    {
        /// <summary>
        /// Teste de funcionamento da API.
        /// </summary>
        Task<TaxResultVM<string>> HealthCheck();
    }
}