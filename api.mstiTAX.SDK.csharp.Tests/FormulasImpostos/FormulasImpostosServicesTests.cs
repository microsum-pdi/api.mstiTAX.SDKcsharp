using api.mstiTAX.SDK.csharp.Enums;
using api.mstiTAX.SDK.csharp.Services.Config;
using api.mstiTAX.SDK.csharp.Services.Formulas;
using api.mstiTAX.SDK.csharp.ViewModels;
using api.mstiTAX.SDK.csharp.ViewModels.Config;
using api.mstiTAX.SDK.csharp.ViewModels.Formulas;

namespace api.mstiTAX.SDK.csharp.Tests.FormulasImpostos
{
    public class FormulasImpostosServicesTests: SharedTests
    {
        private FormulasImpostosServices formulasServices;

        public  FormulasImpostosServicesTests()
        {
            ConfiguraAmbienteSDK();
            formulasServices = new();
        }

        [Fact]
        public async Task IncluiFormula()
        {
            FormulaImpostoVM novaFormula = new()
            {
                Nome = "Cálculo Fórmula Teste",
                Padrao = "Não",
                Descricao = "Nova fórmula de teste",
                Expressao = "Arredonda((Item.Quantidade *  Item.ValorUnitario - Item.Desconto) , 2)"
            };

            ResultVM<FormulaImpostoVM> formulaPack = await formulasServices.Incluir(novaFormula);
            Assert.Equal(EHttpStatusCode.OK, formulaPack.HttpStatusCode);
        }

        [Fact]
        public async Task DuplicaFormula()
        {
            //Id da formula a ser duplicada
            string idFormula = "";

            //Inserção de uma nova Fórmula
            FormulaImpostoVM novaFormula = new()
            {
                Nome = "Cálculo Fórmula Teste",
                Padrao = "Não",
                Descricao = "Nova fórmula de teste",
                Expressao = "Arredonda((Item.Quantidade *  Item.ValorUnitario - Item.Desconto) , 2)"
            };

            ResultVM<FormulaImpostoVM> formulaInserida = await formulasServices.Incluir(novaFormula);

            if (formulaInserida.HttpStatusCode == EHttpStatusCode.OK)
            {
                idFormula = formulaInserida.Data[0].Id;
            }

            ResultVM<FormulaImpostoVM> formulaPack = await formulasServices.Duplicar(idFormula);
            Assert.Equal(EHttpStatusCode.OK, formulaPack.HttpStatusCode);
        }

        [Fact]
        public async Task AtualizaFormula()
        {
            //Inserção de uma nova Fórmula
            FormulaImpostoVM novaFormula = new()
            {
                Nome = "Cálculo Fórmula Teste",
                Padrao = "Não",
                Descricao = "Nova fórmula de teste",
                Expressao = "Arredonda((Item.Quantidade *  Item.ValorUnitario - Item.Desconto) , 2)"
            };

            ResultVM<FormulaImpostoVM> formulaInserida = await formulasServices.Incluir(novaFormula);

            FormulaImpostoVM formulaEditada = new();

            if (formulaInserida.HttpStatusCode == EHttpStatusCode.OK)
            {
                formulaEditada = formulaInserida.Data[0];
                formulaEditada.Nome = "Cálculo Fórmula Atualizado";
            }

            ResultVM<FormulaImpostoVM> formulaPack = await formulasServices.Atualizar(formulaEditada);
            Assert.Equal(EHttpStatusCode.OK, formulaPack.HttpStatusCode);
        }

        [Fact]
        public async Task DeletaFormula()
        {
            //Id da formula a ser excluida
            string idFormula = "";

            //Inserção de uma nova Fórmula
            FormulaImpostoVM novaFormula = new()
            {
                Nome = "Cálculo Fórmula Teste",
                Padrao = "Não",
                Descricao = "Nova fórmula de teste",
                Expressao = "Arredonda((Item.Quantidade *  Item.ValorUnitario - Item.Desconto) , 2)"
            };

            ResultVM<FormulaImpostoVM> formulaInserida = await formulasServices.Incluir(novaFormula);

            if (formulaInserida.HttpStatusCode == EHttpStatusCode.OK)
            {
                idFormula = formulaInserida.Data[0].Id;
            }

            ResultVM<string> formulaPack = await formulasServices.Delete(idFormula);
            Assert.Equal(EHttpStatusCode.OK, formulaPack.HttpStatusCode);
        }

        [Fact]
        public async Task RetornaFormulaPorId()
        {
            //Id da formula a ser consultada
            string idFormula = "";

            //Inserção de uma nova Fórmula
            FormulaImpostoVM novaFormula = new()
            {
                Nome = "Cálculo Fórmula Teste",
                Padrao = "Não",
                Descricao = "Nova fórmula de teste",
                Expressao = "Arredonda((Item.Quantidade *  Item.ValorUnitario - Item.Desconto) , 2)"
            };

            ResultVM<FormulaImpostoVM> formulaInserida = await formulasServices.Incluir(novaFormula);

            if (formulaInserida.HttpStatusCode == EHttpStatusCode.OK)
            {
                idFormula = formulaInserida.Data[0].Id;
            }

            ResultVM<FormulaImpostoVM> formulaPack = await formulasServices.GetById(idFormula);
            Assert.Equal("Cálculo Fórmula Teste", formulaPack.Data[0].Nome);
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
