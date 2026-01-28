using api.mstiTAX.SDK.csharp.ViewModels;
using api.mstiTAX.SDK.csharp.ViewModels.Shared;
using System.Threading.Tasks;

namespace api.mstiTAX.SDK.csharp.Interfaces.NFe
{
    public interface INFeRegrasFiscaisServices : IImposto<RegraFiscalVM>
    {
        Task<TaxResultVM<RegraFiscalVM>> GetAll(RegraFiscalFiltroVM filtro);

        /// <summary>
        /// Exclui todas as regras padrões da NF-e.
        /// </summary>
        /// <returns></returns>
        Task<TaxResultVM<string>> ExcluirRegrasPadroes();
    }
}