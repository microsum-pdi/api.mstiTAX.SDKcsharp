using api.mstiTAX.SDK.csharp.ViewModels;
using Microsoft.AspNetCore.Http;
using System.Threading.Tasks;

namespace api.mstiTAX.SDK.csharp.Interfaces
{
    public interface IIBPTServices
    {
        /// <summary>
        /// Atualiza a tabela IBPT com alíquotas dos tributos aproximados
        /// <para></para> 
        /// 
        /// Atenção! Totos os registros salvos na collection "RegistrosIBPT" serão excluídos antes de incluir os novos dados
        /// </summary>        
        /// <param name="ArquivoCSV">Arquivo .csv com alíquotas dos tributos</param>
        /// <returns></returns>
        Task<TaxResultVM<string>> AtualizaTabelaIBPT(IFormFile ArquivoCSV);
    }
}
