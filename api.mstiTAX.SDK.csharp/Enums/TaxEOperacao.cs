using System.Runtime.InteropServices;
using System.Runtime.Serialization;

namespace api.mstiTAX.SDK.csharp.Enums
{
    /// <summary> 
    /// Tipo de Operação
    /// 
    /// <para>0 - Entrada</para> 
    /// <para>1 - Saída</para> 
    /// </summary> 
    [ComVisible(true)]
    public enum TaxEOperacao
    {
        /// <summary>
        /// 0 - Entrada
        /// </summary>
        [EnumMember(Value = "Entrada")]
        Entrada = 0,

        /// <summary>
        /// 1 - Saída
        /// </summary>
        [EnumMember(Value = "Saida")]
        Saida = 1
    }
}
