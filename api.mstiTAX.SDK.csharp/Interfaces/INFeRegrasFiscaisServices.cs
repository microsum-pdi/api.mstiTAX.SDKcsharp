using api.mstiTAX.SDK.csharp.ViewModels;
using api.mstiTAX.SDK.csharp.ViewModels.Shared;
using System.Threading.Tasks;

namespace api.mstiTAX.SDK.csharp.Interfaces.NFe
{
    public interface INFeRegrasFiscaisServices : IImposto<RegraFiscalVM>
    {
        Task<TaxResultVM<RegraFiscalVM>> GetAll(RegraFiscalFiltroVM filtro);

        /// <summary>
        /// Executa a carga inicial de regras, com todas as regras padrões.
        /// </summary>
        /// <param name="opcoes"></param>        
        /// <returns></returns>        
        Task<TaxResultVM<string>> IncluirRegrasPadroes(OpcoesCargaDeRegrasVM opcoes);

        /// <summary>
        /// Exclui todas as regras padrões da NF-e.
        /// </summary>
        /// <returns></returns>
        Task<TaxResultVM<string>> ExcluirRegrasPadroes();
    }
}