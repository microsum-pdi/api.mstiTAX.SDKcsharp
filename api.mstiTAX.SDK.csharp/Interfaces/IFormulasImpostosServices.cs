using api.mstiTAX.SDK.csharp.ViewModels;
using api.mstiTAX.SDK.csharp.ViewModels.Formulas;

namespace api.mstiTAX.SDK.csharp.Interfaces.Formulas
{
    public interface IFormulasImpostosServices : IImposto<FormulaImpostoVM>
    {
        /// <summary>
        /// Realiza a carga inicial das fórmulas de imposto.
        /// </summary>
        /// <returns></returns>
        public Task<TaxResultVM<string>> IncluirFormulasPadroes();

        /// <summary>
        /// Remove todas as fórmulas registradas previamente.
        /// </summary>
        /// <returns></returns>
        public Task<TaxResultVM<string>> ExcluirFormulasPadroes();
    }
}
