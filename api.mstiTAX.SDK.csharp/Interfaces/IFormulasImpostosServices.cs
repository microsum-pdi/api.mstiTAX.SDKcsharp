using api.mstiTAX.SDK.csharp.ViewModels;
using api.mstiTAX.SDK.csharp.ViewModels.Formulas;
using System.Threading.Tasks;

namespace api.mstiTAX.SDK.csharp.Interfaces.Formulas
{
    public interface IFormulasImpostosServices : IImposto<FormulaImpostoVM>
    {
        /// <summary>
        /// Remove todas as fórmulas registradas previamente.
        /// </summary>
        /// <returns></returns>
        Task<TaxResultVM<string>> ExcluirFormulasPadroes();

        /// <summary>
        /// Obtem todas as fórmulas de impostos cadastradas.
        /// </summary>
        /// <returns></returns>
        Task<TaxResultVM<FormulaImpostoVM>> GetAllPadrao(int limit = 100, int skip = 0, string filter = "", string padrao = "");
    }
}
