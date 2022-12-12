using api.mstiTAX.SDK.csharp.Enums;
using api.mstiTAX.SDK.csharp.Services.Config;
using api.mstiTAX.SDK.csharp.Services.Config.ViewModels.Input;
using api.mstiTAX.SDK.csharp.Services.Formulas;
using api.mstiTAX.SDK.csharp.Services.Formulas.ViewModels.Input;
using api.mstiTAX.SDK.csharp.ViewModels;
using api.mstiTAX.SDKcsharp.ViewModels;
using AutoMapper;

namespace api.mstiTAX.SDK.csharp.Tests.FormulasImpostos
{
    public class FormulasImpostosServicesTests
    {
        private FormulasImpostosServices formulasServices;
        private readonly IMapper _mapper;

        public  FormulasImpostosServicesTests()
        {
            _ =  ConfigAmbienteSDKServices.ConfiguraAmbiente(
                new ConfigAmbienteSDK("E4696408AE3810EE66C261AAD9C47B4EC27037186A693665B724518908986853", "https://localhost:5001"));
            formulasServices = new FormulasImpostosServices(_mapper);
        }

        [Fact]
        public async Task IncluiFormula()
        {
            FormulaImpostoVM novaFormula = new();

            novaFormula.Nome = "Cálculo Fórmula Teste";
            novaFormula.Padrao = "Não";
            novaFormula.Descricao = "Nova fórmula de teste";
            novaFormula.Expressao = "Arredonda((Item.Quantidade *  Item.ValorUnitario - Item.Desconto) , 2)";

            ResultVM<FormulaImpostoVM> formulaPack = await formulasServices.Incluir(novaFormula);
            Assert.Equal(EHttpStatusCode.OK, formulaPack.HttpStatusCode);
        }

        [Fact]
        public async Task DuplicaFormula()
        {
            string idFormula = "639332b74d1e3a1531a74a9d";
            
            ResultVM<FormulaImpostoVM> formulaPack = await formulasServices.Duplicar(idFormula);
            Assert.Equal(EHttpStatusCode.OK, formulaPack.HttpStatusCode);
        }

        [Fact]
        public async Task AtualizaFormula()
        {
            FormulaImpostoVM formulaEditada = new();

            formulaEditada.Id = "639332b74d1e3a1531a74a9d";
            formulaEditada.Nome = "Cálculo Fórmula Teste Atualizado";
            formulaEditada.Padrao = "Não";
            formulaEditada.Descricao = "Nova fórmula de teste";
            formulaEditada.Expressao = "Arredonda((Item.Quantidade *  Item.ValorUnitario + Item.Desconto) , 2)";

            ResultVM<FormulaImpostoVM> formulaPack = await formulasServices.Atualizar(formulaEditada);
            Assert.Equal(EHttpStatusCode.OK, formulaPack.HttpStatusCode);
        }

        [Fact]
        public async Task DeletaFormula()
        {
            //Inserir id de uma formula para exclusão
            string idFormula = "6393786fc0790bfe34431ca2";

            ResultVM<string> formulaPack = await formulasServices.Delete(idFormula);
            Assert.Equal(EHttpStatusCode.OK, formulaPack.HttpStatusCode);
        }

        [Fact]
        public async Task RetornaFormulaPorId()
        {
            ResultVM<FormulaImpostoVM> formulaPack = await formulasServices.GetById("639720a7bc46190219bd76eb");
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
