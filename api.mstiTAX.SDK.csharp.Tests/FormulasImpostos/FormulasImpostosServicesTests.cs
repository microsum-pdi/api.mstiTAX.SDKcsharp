using api.mstiTAX.SDK.csharp.Enums;
using api.mstiTAX.SDK.csharp.Services.Formulas;
using api.mstiTAX.SDK.csharp.Services.SDKService;
using api.mstiTAX.SDK.csharp.ViewModels;
using api.mstiTAX.SDK.csharp.ViewModels.Config;
using api.mstiTAX.SDK.csharp.ViewModels.Formulas;

namespace api.mstiTAX.SDK.csharp.Tests.FormulasImpostos
{
    public class FormulasImpostosServicesTests
    {
        private FormulasImpostosServices formulasServices;
        private TaxSDKServices _taxSDKServices;

        private TaxResultVM<FormulaImpostoVM> formula;

        public FormulasImpostosServicesTests()
        {
            formula = new();
            formulasServices = new(new ConfigAmbienteSDK(Token, URL));
            _taxSDKServices = new(new ConfigAmbienteSDK(Token, URL));
            GetData();
        }

        public async Task GetData()
        {
            if(formula?.GetFirstData()?.Id != null)
            {
                return;
            }

            string nome = Guid.NewGuid().ToString();

            formula.Data.Add(new(                
                "Não",
                "Cálculo Fórmula Teste 2 - " + nome,
                "Nova fórmula de teste",
                "Arredonda((Item.Quantidade *  Item.ValorUnitario - Item.Desconto) , 2)"
            ));

            formula = await _taxSDKServices.ServicoFormulasImpostos()
                                           .Incluir(formula.GetFirstData());

        }

        [Fact]
        public async Task IncluiFormula()
        {
            GetData();

            FormulaImpostoVM novaFormula = formula.GetFirstData();

            TaxResultVM<FormulaImpostoVM> formulaPack = await formulasServices.Incluir(novaFormula);
            Assert.Equal(TaxEHttpStatusCode.OK, formulaPack.HttpStatusCode);
        }

        [Fact]
        public async Task DuplicaFormula()
        {
            string idFormula = formula.GetFirstData().Id;

            TaxResultVM<FormulaImpostoVM> formulaPack = await _taxSDKServices.ServicoFormulasImpostos()
                                                                          .Duplicar(idFormula);
            Assert.NotEqual(TaxEHttpStatusCode.OK, formulaPack.HttpStatusCode);
        }

        [Fact]
        public async Task AtualizaFormula()
        {
            FormulaImpostoVM formulaEditada = formula.GetFirstData();
            
            formulaEditada.Id= formula.GetFirstData().Id;
            formulaEditada.Nome = "Cálculo Fórmula Atualizado";
            
            TaxResultVM<FormulaImpostoVM> formulaPack = await formulasServices.Atualizar(formulaEditada);
            Assert.NotEqual(TaxEHttpStatusCode.OK, formulaPack.HttpStatusCode);
        }

        [Fact]
        public async Task DeletaFormula()
        {            
            //Id da formula a ser excluida
            string idFormula = "";

            FormulaImpostoVM novaFormula = new(
                "Não",
                "Cálculo Fórmula Teste 2" + Guid.NewGuid().ToString(),                
                "Nova fórmula de teste",
                "Arredonda((Item.Quantidade *  Item.ValorUnitario - Item.Desconto) , 2)"
            );

            TaxResultVM<FormulaImpostoVM> formulaPack = await _taxSDKServices.ServicoFormulasImpostos()
                                                                          .Incluir(novaFormula);

            idFormula = formulaPack.GetFirstData().Id;

            TaxResultVM<string> formulaDeletada = await _taxSDKServices.ServicoFormulasImpostos()
                                                                    .Delete(idFormula);

            Assert.Equal(TaxEHttpStatusCode.OK, formulaDeletada.HttpStatusCode);
        }

        [Fact]
        public async Task RetornaFormulaPorId()
        {
            string idFormula = formula.GetFirstData().Id;

            TaxResultVM<FormulaImpostoVM> formulaPack = await formulasServices.GetById(idFormula);
            Assert.Equal(TaxEHttpStatusCode.OK, formulaPack.HttpStatusCode);
        }

        [Fact]
        public async Task RetornaTodasFormulas()
        {
            TaxResultVM<FormulaImpostoVM> formulasPack = await formulasServices.GetAll();
            Assert.Equal(TaxEHttpStatusCode.OK, formulasPack.HttpStatusCode);
        }

        [Fact]
        public async Task IncluirTodasFormulasPadroes()
        {
            TaxResultVM<string> formulaPack = await formulasServices.IncluirFormulasPadroes();
            Assert.Equal(TaxEHttpStatusCode.OK, formulaPack.HttpStatusCode);
        }

        [Fact]
        public async Task ExcluirTodasFormulasPadroes()
        {
            TaxResultVM<string> formulaPack = await formulasServices.ExcluirFormulasPadroes();
            //Esse método tende a falhar para que a integridade do banco seja mantida
            Assert.Equal(TaxEHttpStatusCode.BadRequest, formulaPack.HttpStatusCode);
        }
    }
}
