using System.Runtime.InteropServices;
using System.Runtime.Serialization;

namespace api.mstiTAX.SDK.csharp.Enums
{
    /// <summary> 
    /// Finalidade de emissão da NF-e
    /// 
    /// <para>1 - NF-e normal</para> 
    /// <para>2 - NF-e complementar</para> 
    /// <para>3 - NF-e de ajuste</para> 
    /// <para>4 - Devolução de mercadoria</para> 
    /// </summary> 
    [ComVisible(true)]
    public enum TaxEFinNFe
    {
        /// <summary>
        /// 1 - NF-e normal
        /// </summary>
        [EnumMember(Value = "Normal")]
        Normal = 1,

        /// <summary>
        /// 2 - NF-e complementar
        /// </summary>
        [EnumMember(Value = "Complementar")]
        Complementar = 2,

        /// <summary>
        /// 3 - NF-e de ajuste
        /// </summary>
        [EnumMember(Value = "Ajuste")]
        Ajuste = 3,

        /// <summary>
        /// 4 - Devolução de mercadoria
        /// </summary>
        [EnumMember(Value = "Devolucao")]
        Devolucao = 4,
    }
}
