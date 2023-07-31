using System.Runtime.Serialization;

namespace api.mstiTAX.SDK.csharp.Enums
{
    public enum TaxETipoDados
    {
        [EnumMember(Value = "Numerico")]
        Numerico = 0,

        [EnumMember(Value = "Texto")]
        Texto = 1
    }
}
