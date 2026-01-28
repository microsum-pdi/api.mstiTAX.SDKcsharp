using api.mstiTAX.SDK.csharp.ViewModels;
using api.mstiTAX.SDK.csharp.ViewModels.NFSe;
using api.mstiTAX.SDK.csharp.ViewModels.Shared;
using System;
using System.Threading.Tasks;

namespace api.mstiTAX.SDK.csharp.Interfaces
{
    internal interface INFSeRegrasFiscaisServices : IImposto<RegraFiscalNFSeVM>
    {
        Task<TaxResultVM<RegraFiscalNFSeVM>> GetAll(RegraFiscalFiltroVM filtro);
        
        /// <summary>
        /// Exclui todas as regras padrões da NFS-e.
        /// </summary>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        Task<TaxResultVM<string>> ExcluirRegrasPadroes();
    }
}