using api.mstiTAX.SDK.csharp.ViewModels;
using api.mstiTAX.SDK.csharp.ViewModels.NFSe;
using System.Threading.Tasks;

namespace api.mstiTAX.SDK.csharp.Interfaces
{
    public interface INFSeRegrasFiscaisServices : IImposto<RegraFiscalNFSeVM>
    {
        Task<TaxResultVM<RegraFiscalNFSeVM>> GetAll(RegraFiscalNFSeFiltroVM filtro);
    }
}