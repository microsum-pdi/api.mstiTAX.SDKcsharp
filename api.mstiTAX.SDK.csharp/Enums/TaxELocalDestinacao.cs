using System.Runtime.InteropServices;
using System.Runtime.Serialization;

namespace api.mstiTAX.SDK.csharp.Enums
{
    /// <summary> 
    /// Local de destinação das mercadorias (idDest)
    /// 
    /// <para>1 - Interna</para> 
    /// <para>2 - Interestadual</para> 
    /// <para>3 - Internacional</para> 
    /// </summary> 
    [ComVisible(true)]
    public enum TaxELocalDestinacao
    {
        /// <summary>
        /// 1 - Interna
        /// </summary>
        [EnumMember(Value = "Interna")]
        Interna = 1,

        /// <summary>
        /// 2 - Interestadual
        /// </summary>
        [EnumMember(Value = "Interestadual")]
        Interestadual = 2,

        /// <summary>
        /// 3 - Internacional
        /// </summary>
        [EnumMember(Value = "Internacional")]
        Internacional = 3
    }
}
