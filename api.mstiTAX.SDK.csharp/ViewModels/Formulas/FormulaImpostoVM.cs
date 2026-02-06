using Newtonsoft.Json;
using NJsonSchema.Annotations;
using System;

namespace api.mstiTAX.SDK.csharp.ViewModels.Formulas
{
    [JsonSchemaExtensionData("example",
@"{
    ""padrao"": ""Não"",
    ""AtualizacaoResponsavel"": ""usuario@dominio.com.br"",
    ""nome"": ""Credito Simples Nacional"",    
    ""descricao"": ""Valor do crédito do ICMS que pode ser aproveitado nos termos do art. 23 da LC 123 (Simples Nacional)"",
    ""expressao"": ""Arredonda((Emitente.pCredSN / 100 * (Item.Quantidade * Item.ValorUnitario - Item.Desconto + (Item.Seguro + Item.Frete + Item.Despesas))), 2)""
}")]
    public class FormulaImpostoVM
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
        }

        /// <summary>
        /// Identificador único da fórmula no banco de dados
        /// </summary>
        [JsonProperty(Order = 1)]
        public string Id { get; set; }

        /// <summary>
        /// Descrição do responsável pela última atualização da fórmula
        /// </summary>
        [JsonProperty(Order = 2)]
        public string AtualizacaoResponsavel { get; set; } = "MICROSUM TECNOLOGIA";

        /// <summary>
        /// Data da última atualização da fórmula (formato yyyy-MM-dd hh:mm:ss)
        /// </summary>
        [JsonProperty(Order = 3)]
        public DateTime? AtualizacaoData { get; set; }

        /// <summary> 
        /// Nome resumido da fórmula 
        /// <para>Deve ser um nome curto e não pode iniciar com "MSTI-"</para> 
        /// </summary> 
        [JsonProperty(Order = 4)]
        public string Nome { get; set; }

        /// <summary>
        /// Indica que esta é uma fórmula padrão, definida pela Microsum, portanto, não pode ser editada pelo usuário comum
        /// </summary>
        [JsonProperty(Order = 5)]
        public string Padrao { get; set; }

        /// <summary>
        /// Texto que descreve a fórmula
        /// </summary>
        [JsonProperty(Order = 6)]
        public string Descricao { get; set; }

        /// <summary>
        /// Expressão matemática da fórmula
        /// </summary>
        [JsonProperty(Order = 7)]
        public string Expressao { get; set; }
    }
}