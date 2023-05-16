using api.mstiTAX.SDK.csharp.ViewModels;

namespace api.mstiTAX.SDK.csharp.Interfaces
{
    public interface IHealthCheckService
    {
        Task<ResultVM<string>> HealthCheck();
    }
}