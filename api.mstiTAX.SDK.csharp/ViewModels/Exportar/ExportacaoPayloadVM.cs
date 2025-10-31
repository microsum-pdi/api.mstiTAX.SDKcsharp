using NJsonSchema.Annotations;
using System.Collections.Generic;

namespace api.mstiTAX.SDK.csharp.ViewModels.Exportar
{
    [JsonSchemaExtensionData("example", 
    @"{
        ""RegrasNFe"": [
        ],
        ""RegrasNFCe"": [
        ],
        ""Formulas"": [
        ]
    }")]
    public class ExportacaoPayloadVM
    {
        public List<string> RegrasNFe { get; set; }
        public List<string> RegrasNFCe { get; set; }
        public List<string> Formulas { get; set; }
    }
}
