using System.Runtime.InteropServices;
using System.Runtime.Serialization;

namespace api.mstiTAX.SDK.csharp.Enums
{
    /// <summary> 
    /// Tipo de destinação das mercadorias
    /// 
    /// <para>1 - Comercio</para> 
    /// <para>2 - Consumo</para> 
    /// </summary> 
    [ComVisible(true)]
    public enum TaxEDestinacao
    {
        /// <summary>
        /// 1 - Comercio
        /// </summary>
        [EnumMember(Value = "Comercio")]
        Comercio = 1,

        /// <summary>
        /// 2 - Consumo
        /// </summary>
        [EnumMember(Value = "Consumo")]
        Consumo = 2
    }
}