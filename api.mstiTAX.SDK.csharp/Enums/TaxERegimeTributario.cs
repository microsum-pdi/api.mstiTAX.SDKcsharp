using System.Runtime.InteropServices;
using System.Runtime.Serialization;

namespace api.mstiTAX.SDK.csharp.Enums
{
    /// <summary> 
    /// Código de Regime Tributário
    /// 
    /// <para>1 - Simples Nacional</para> 
    /// <para>2 - Simples Nacional, excesso sublimite de receita bruta</para> 
    /// <para>3 - Regime Normal</para> 
    /// </summary> 
    [ComVisible(true)]
    public enum TaxERegimeTributario
    {
        /// <summary>
        /// 1 - Simples Nacional
        /// </summary>
        [EnumMember(Value = "SimplesNacional")]
        SimplesNacional = 1,

        /// <summary>
        /// 2 - Simples Nacional, excesso sublimite de receita bruta
        /// </summary>
        [EnumMember(Value = "SimplesNacionalExcessoSublimiteReceitaBruta")]
        SimplesNacionalExcessoSublimiteReceitaBruta = 2,

        /// <summary>
        /// 3 - Regime Normal
        /// </summary>
        [EnumMember(Value = "RegimeNormal")]
        RegimeNormal = 3
    }
}