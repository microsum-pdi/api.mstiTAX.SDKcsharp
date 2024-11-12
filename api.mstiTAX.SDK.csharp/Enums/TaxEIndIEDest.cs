using System.Runtime.InteropServices;
using System.Runtime.Serialization;

namespace api.mstiTAX.SDK.csharp.Enums
{
    /// <summary> 
    /// Indicador da IE do Destinatário
    /// 
    /// <para>1 - Contribuinte ICMS</para> 
    /// <para>2 - Contribuinte isento de Inscrição no cadastro de Contribuintes do ICMS</para> 
    /// <para>9 - Não Contribuinte, que pode ou não possuir Inscrição Estadual no Cadastro de Contribuintes do ICMS</para> 
    /// </summary> 
    [ComVisible(true)]
    public enum TaxEIndIEDest
    {
        /// <summary>
        /// 1 - Contribuinte ICMS
        /// </summary>
        [EnumMember(Value = "ContribuinteICMS")]
        ContribuinteICMS = 1,

        /// <summary>
        /// 2 - Contribuinte isento de Inscrição no cadastro de Contribuintes do ICMS
        /// </summary>
        [EnumMember(Value = "ContribuinteIsentoDeInscricao")]
        ContribuinteIsentoDeInscricao = 2,

        /// <summary>
        /// 9 - Não Contribuinte, que pode ou não possuir Inscrição Estadual no Cadastro de Contribuintes do ICMS
        /// </summary>
        [EnumMember(Value = "NaoContribuinte")]
        NaoContribuinte = 9
    }
}
