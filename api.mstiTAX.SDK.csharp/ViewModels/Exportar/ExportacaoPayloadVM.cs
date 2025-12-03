using NJsonSchema.Annotations;
using System.Runtime.InteropServices;

namespace api.mstiTAX.SDK.csharp.ViewModels.Exportar
{
    [ComVisible(true)]
    [ClassInterface(ClassInterfaceType.AutoDual)]
    [AutoGuid]
    [JsonSchemaExtensionData("example", 
    @"{
        ""RegrasNFe"": [],
        ""RegrasNFCe"": [],
        ""RegrasNFSe"": [],
        ""Formulas"": []
    }")]
    public class ExportacaoPayloadVM
    {
        public string[] RegrasNFe { get; set; }
        
        public string[] RegrasNFCe { get; set; }

        public string[] RegrasNFSe { get; set; }

        public string[] Formulas { get; set; }
    }
}
