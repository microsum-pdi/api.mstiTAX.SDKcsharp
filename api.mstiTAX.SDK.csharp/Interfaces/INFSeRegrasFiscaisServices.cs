using api.mstiTAX.SDK.csharp.ViewModels;
using api.mstiTAX.SDK.csharp.ViewModels.NFSe;
using api.mstiTAX.SDK.csharp.ViewModels.Shared;
using System;
using System.Threading.Tasks;

namespace api.mstiTAX.SDK.csharp.Interfaces
{
    public interface INFSeRegrasFiscaisServices : IImposto<RegraFiscalNFSeVM>
    {
        Task<TaxResultVM<RegraFiscalNFSeVM>> GetAll(RegraFiscalFiltroVM filtro);
    }
}