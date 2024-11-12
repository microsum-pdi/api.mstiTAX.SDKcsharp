using System.Runtime.InteropServices;
using System.Runtime.Serialization;

namespace api.mstiTAX.SDK.csharp.Enums
{
    /// <summary>
    /// Identificação do tipo de imposto a ser calculado
    /// </summary>
    [ComVisible(true)]
    public enum TaxETipoImposto
    {
        /// <summary>
        /// Valor do crédito do ICMS que pode ser aproveitado nos termos do art. 23 da LC 123 (Simples Nacional)
        /// </summary>
        [EnumMember(Value = "CredICMSSN")]
        CredICMSSN,

        /// <summary>
        /// ICMS - Imposto sobre Circulação de Mercadorias e Serviços
        /// </summary>
        [EnumMember(Value = "ICMS")]
        ICMS,

        /// <summary>
        /// ICMS - Substituição Tributária
        /// </summary>
        [EnumMember(Value = "ICMSST")]
        ICMSST,

        /// <summary>
        /// IPI - Imposto sobre Produtos Industrializados
        /// </summary>
        [EnumMember(Value = "IPI")]
        IPI,

        /// <summary>
        /// PIS - Programa de Integração Social
        /// </summary>
        [EnumMember(Value = "PIS")]
        PIS,

        /// <summary>
        /// COFINS - Contribuição para o Financiamento da Seguridade Social
        /// </summary>
        [EnumMember(Value = "COFINS")]
        COFINS,

        /// <summary>
        /// II - Imposto de Importação
        /// </summary>
        [EnumMember(Value = "II")]
        II,

        /// <summary>
        /// ISSQN - Imposto Sobre Serviço de Qualquer Natureza
        /// </summary>
        [EnumMember(Value = "ISSQN")]
        ISSQN
    }
}