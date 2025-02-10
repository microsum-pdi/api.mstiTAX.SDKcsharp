using NJsonSchema.Annotations;

namespace api.mstiTAX.SDK.csharp.ViewModels.Shared
{
    [JsonSchemaExtensionData("example",
    @"{
        ""EmitenteIndustrialOuEquiparado"": ""Sim"",
        ""EmiteNotaFiscalDeImportacao"": ""Sim"",
        ""EmiteNotaFiscalDeProdutosMonofasico"": ""Sim"",
        ""EmitenteLucroReal"": ""Sim""
    }")]
    public class OpcoesCargaDeRegrasVM
    {
        /// <summary> 
        /// Indica se o emitente é industrial ou equiparado a industrial 
        /// <para></para> 
        /// <para>"Sim" -> Inclui regras relacionados ao cálculo do IPI (Imposto sobre Produtos Industrializados)</para> 
        /// <para></para> 
        /// <para>"Não" ou "" -> Não inclui regras relacionadas ao IPI (Imposto sobre Produtos Industrializados)</para> 
        /// </summary> 
        public string EmitenteIndustrialOuEquiparado { get; set; }

        /// <summary> 
        /// Indica se o emitente emite nota fiscal de importação
        /// <para></para> 
        /// <para>"Sim" -> Inclui regras relacionados ao cálculo do II (Imposto de Importação)</para> 
        /// <para></para> 
        /// <para>"Não" ou "" -> Não inclui regras relacionadas ao II (Imposto de Importação)</para> 
        /// </summary> 
        public string EmiteNotaFiscalDeImportacao { get; set; }

        /// <summary> 
        /// Indica se o emitente emite nota fiscal de produtos monofásicos
        /// <para></para> 
        /// <para>"Sim" -> Inclui regras relacionados ao cálculo do ICMS Monofásico de Combustíveis</para> 
        /// <para></para> 
        /// <para>"Não" ou "" -> Não inclui regras relacionadas ao ICMS Monofásico de Combustíveis</para> 
        /// </summary> 
        public string EmiteNotaFiscalDeProdutosMonofasico { get; set; }

        /// <summary> 
        /// Indica se o emitente emite nota fiscal está no lucro real (cumulativo ou não-cumulativo)
        /// <para></para> 
        /// <para>"Sim" -> Inclui regras relacionados ao cálculo do PIS e COFINS</para> 
        /// <para></para> 
        /// <para>"Não" ou "" -> Não inclui regras relacionadas ao PIS e COFINS</para> 
        /// </summary> 
        public string EmitenteLucroReal { get; set; }
    }
}
