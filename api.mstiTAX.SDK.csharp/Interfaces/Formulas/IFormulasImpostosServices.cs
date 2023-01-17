using api.mstiTAX.SDK.csharp.ViewModels;
using api.mstiTAX.SDK.csharp.ViewModels.Formulas;


namespace api.mstiTAX.SDK.csharp.Interfaces.Formulas
{
    public interface IFormulasImpostosServices : IImposto<FormulaImpostoVM>
    {

        public Task<ResultVM<string>> IncluirFormulasPadroes();


        public Task<ResultVM<string>> ExcluirFormulasPadroes();
    }
}
