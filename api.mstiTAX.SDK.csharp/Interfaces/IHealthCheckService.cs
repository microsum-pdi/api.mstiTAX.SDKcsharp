using api.mstiTAX.SDK.csharp.ViewModels;

namespace api.mstiTAX.SDK.csharp.Interfaces
{
    public interface IHealthCheckServices
    {
        Task<ResultVM<string>> HealthCheck();
    }
}