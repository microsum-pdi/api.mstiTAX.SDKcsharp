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

        private ResultVM<FormulaImpostoVM> formula;

        public FormulasImpostosServicesTests()
        {
            formula = new();

            ConfigAmbienteSDK config = new("2ad82c82c282e816cac0a978dac9fdc534b46bf7",
                                       "http://192.168.1.250:9204/api.mstiTAX");

            formulasServices = new(config);
            _taxSDKServices = new(config);
        }

        public async Task GetData()
        {
            if(formula?.GetFirstData()?.Id != null)
            {
                return;
            }

            formula.Data.Add(new()
            {
                Nome = "Cálculo Fórmula Teste 2",
                Padrao = "Não",
                Descricao = "Nova fórmula de teste",
                Expressao = "Arredonda((Item.Quantidade *  Item.ValorUnitario - Item.Desconto) , 2)"
            });

            formula = await _taxSDKServices.ServicoFormulasImpostos()
                                           .Incluir(formula.GetFirstData());

        }

        [Fact]
        public async Task IncluiFormula()
        {
            GetData();
            
            FormulaImpostoVM novaFormula = formula.GetFirstData();

            ResultVM<FormulaImpostoVM> formulaPack = await formulasServices.Incluir(novaFormula);
            Assert.Equal(EHttpStatusCode.OK, formulaPack.HttpStatusCode);
        }

        [Fact]
        public async Task DuplicaFormula()
        {
            await GetData();

            string idFormula = formula.GetFirstData().Id;

            ResultVM<FormulaImpostoVM> formulaPack = await _taxSDKServices.ServicoFormulasImpostos()
                                                                          .Duplicar(idFormula);
            Assert.Equal(EHttpStatusCode.OK, formulaPack.HttpStatusCode);
        }

        [Fact]
        public async Task AtualizaFormula()
        {
            await GetData();

            FormulaImpostoVM formulaEditada = formula.GetFirstData();
            
            formulaEditada.Nome = "Cálculo Fórmula Atualizado";
            
            ResultVM<FormulaImpostoVM> formulaPack = await formulasServices.Atualizar(formulaEditada);
            Assert.Equal(EHttpStatusCode.OK, formulaPack.HttpStatusCode);
        }

        [Fact]
        public async Task DeletaFormula()
        {
            
            //Id da formula a ser excluida
            string idFormula = "";

            FormulaImpostoVM novaFormula = new()
            {
                Nome = "Cálculo Fórmula Teste 2",
                Padrao = "Não",
                Descricao = "Nova fórmula de teste",
                Expressao = "Arredonda((Item.Quantidade *  Item.ValorUnitario - Item.Desconto) , 2)"
            };

            ResultVM<FormulaImpostoVM> formulaPack = await _taxSDKServices.ServicoFormulasImpostos()
                                                                          .Incluir(novaFormula);

            idFormula = formulaPack.GetFirstData().Id;

            ResultVM<string> formulaDeletada = await _taxSDKServices.ServicoFormulasImpostos()
                                                                    .Delete(idFormula);

            Assert.Equal(EHttpStatusCode.OK, formulaDeletada.HttpStatusCode);
        }

        [Fact]
        public async Task RetornaFormulaPorId()
        {
            await GetData();

            string idFormula = formula.GetFirstData().Id;

            ResultVM<FormulaImpostoVM> formulaPack = await formulasServices.GetById(idFormula);
            Assert.Equal(EHttpStatusCode.OK, formulaPack.HttpStatusCode);
        }

        [Fact]
        public async Task RetornaTodasFormulas()
        {
            ResultVM<FormulaImpostoVM> formulasPack = await formulasServices.GetAll();
            Assert.Equal(EHttpStatusCode.OK, formulasPack.HttpStatusCode);
        }

        [Fact]
        public async Task IncluirTodasFormulasPadroes()
        {
            ResultVM<string> formulaPack = await formulasServices.IncluirFormulasPadroes();
            Assert.Equal(EHttpStatusCode.OK, formulaPack.HttpStatusCode);
        }

        [Fact]
        public async Task ExcluirTodasFormulasPadroes()
        {
            ResultVM<string> formulaPack = await formulasServices.ExcluirFormulasPadroes();
            //Esse método tende a falhar para que a integridade do banco seja mantida
            Assert.Equal(EHttpStatusCode.BadRequest, formulaPack.HttpStatusCode);
        }
    }
}
