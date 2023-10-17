using api.mstiTAX.SDK.csharp.ViewModels;
using api.mstiTAX.SDK.csharp.ViewModels.Shared;

namespace api.mstiTAX.SDK.csharp.Interfaces.NFe
{
    public interface INFeRegrasFiscaisServices : IImposto<RegraFiscalVM>
    {
        public Task<TaxResultVM<RegraFiscalVM>> GetAll(RegraFiscalFiltroVM filtro);

        /// <summary>
        /// Executa a carga inicial de regras, com todas as regras padrões.
        /// </summary>
        /// <param name="regra"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public Task<TaxResultVM<string>> IncluirRegrasPadroes();

        /// <summary>
        /// Exclui todas as regras padrões da NF-e.
        /// </summary>
        /// <param name="regra"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public Task<TaxResultVM<string>> ExcluirRegrasPadroes();
    }
}