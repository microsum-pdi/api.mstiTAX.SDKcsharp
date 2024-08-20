using api.mstiTAX.SDK.csharp.ViewModels;
using api.mstiTAX.SDK.csharp.ViewModels.Shared;
using System.Threading.Tasks;

namespace api.mstiTAX.SDK.csharp.Interfaces
{
    public interface IConfiguracoesAmbienteServices
    {
        /// <summary>
        /// Obtem as configurações do ambiente da empresa, configurado na API.TAX.
        /// </summary>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        Task<TaxResultVM<ConfiguracoesTaxVM>> ObtemConfiguracoes();
        
        /// <summary>
        /// Configura o ambiente da empresa, na API.TAX.
        /// </summary>
        /// <param name="configuracoes"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        Task<TaxResultVM<ConfiguracoesTaxVM>> AtualizaConfiguracoes(ConfiguracoesTaxVM configuracoes);
    }
}