using api.mstiTAX.SDK.csharp.ViewModels;
using api.mstiTAX.SDK.csharp.ViewModels.Shared;
using System.Threading.Tasks;


namespace api.mstiTAX.SDK.csharp.Interfaces
{
    public interface INFCeRegrasFiscaisServices : IImposto<RegraFiscalVM>
    {
        Task<TaxResultVM<RegraFiscalVM>> GetAll(RegraFiscalFiltroVM filtro);

        /// <summary>
        /// Executa a carga inicial de regras, com todas as regras padrões.
        /// </summary>
        /// <param name="regra"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        Task<TaxResultVM<string>> IncluirRegrasPadroes();

        /// <summary>
        /// Exclui todas as regras padrões da NFC-e.
        /// </summary>
        /// <param name="regra"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        Task<TaxResultVM<string>> ExcluirRegrasPadroes();
    }
}
