using api.mstiTAX.SDK.csharp.Resources;
//using api.mstiTAX.SDK.csharp.ViewModels.Notifications;
using Newtonsoft.Json;
using NJsonSchema.Annotations;

namespace api.mstiTAX.SDK.csharp.ViewModels.Formulas
{
    [JsonSchemaExtensionData("example",
@"{
    ""padrao"": ""Não"",
    ""nome"": ""Credito Simples Nacional"",    
    ""descricao"": ""Valor do crédito do ICMS que pode ser aproveitado nos termos do art. 23 da LC 123 (Simples Nacional)"",
    ""expressao"": ""Arredonda((Emitente.pCredSN / 100 * (Item.Quantidade * Item.ValorUnitario - Item.Desconto + (Item.Seguro + Item.Frete + Item.Despesas))), 2)""
}")]
    public class FormulaImpostoVM //: TaxNotificavel
    {
        public FormulaImpostoVM(
            string Padrao,
            string Nome,
            string Descricao,
            string Expressao
            )
        {
            this.Padrao = Padrao;
            this.Nome = Nome;
            this.Descricao = Descricao;
            this.Expressao = Expressao;

            //ExecutaValidacoes();
        }

        //private void ExecutaValidacoes()
        //{
        //    if (Padrao == "Sim")
        //    {
        //        AddNotification("FormulaImposto.Padrao (" + Padrao + ")", TaxResources.ViolacaoFormulaPadrao);
        //    }

        //    if (string.IsNullOrEmpty(Nome))
        //    {
        //        AddNotification("FormulaImposto.Nome ('')", TaxResources.FormulaNomeInvalido);
        //    }
        //    else
        //    {
        //        if (Nome.StartsWith("MSTI-"))
        //        {
        //            AddNotification("FormulaImposto.Nome (" + Nome + ")", TaxResources.FormulaViolacaoDeNomeReservado);
        //        }
        //    }

        //    if (string.IsNullOrEmpty(Descricao))
        //    {
        //        AddNotification("FormulaImposto.Descrição ('')", TaxResources.FormulaDescricaoInvalida);
        //    }

        //    if (string.IsNullOrEmpty(Expressao))
        //    {
        //        AddNotification("FormulaImposto.Expressao ('')", TaxResources.FormulaExpressaoInvalida);
        //    }
        //    else
        //    {
        //        if (Expressao.Contains("="))
        //        {
        //            AddNotification("FormulaImposto.Expressao (" + Expressao + ")", TaxResources.FormulaExpressaoCaracterInvalido);
        //        }
        //    }
        //}

        /// <summary>
        /// Identificador único da fórmula no banco de dados
        /// </summary>
        [JsonProperty(Order = 1)]
        public string Id { get; set; }

        /// <summary> 
        /// Nome resumido da fórmula 
        /// <para>Deve ser um nome curto e não pode iniciar com "MSTI-"</para> 
        /// </summary> 
        [JsonProperty(Order = 2)]
        public string Nome { get; set; }

        /// <summary>
        /// Indica que esta é uma fórmula padrão, definida pela Microsum, portanto, não pode ser editada pelo usuário comum
        /// </summary>
        public string Padrao { get; set; }

        /// <summary>
        /// Texto que descreve a fórmula
        /// </summary>
        [JsonProperty(Order = 4)]
        public string Descricao { get; set; }

        /// <summary>
        /// Expressão matemática da fórmula
        /// </summary>
        [JsonProperty(Order = 5)]
        public string Expressao { get; set; }
    }
}