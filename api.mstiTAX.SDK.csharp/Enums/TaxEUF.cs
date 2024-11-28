using System.Runtime.InteropServices;
using System.Runtime.Serialization;

namespace api.mstiTAX.SDK.csharp.Enums
{
    [ComVisible(true)]
    public enum TaxEUF
    {
        /// Qualquer
        [EnumMember(Value = "Qualquer")]
        Qualquer = 00,

        /// Acre
        [EnumMember(Value = "AC")]
        AC = 12,

        /// Alagoas
        [EnumMember(Value = "AL")]
        AL = 27,

        /// Amapá
        [EnumMember(Value = "AP")]
        AP = 16,

        /// Amazonas
        [EnumMember(Value = "AM")]
        AM = 13,

        /// Bahia
        [EnumMember(Value = "BA")]
        BA = 29,

        /// Ceará
        [EnumMember(Value = "CE")]
        CE = 23,

        /// Distrito Federal
        [EnumMember(Value = "DF")]
        DF = 53,

        /// Espírito Santo
        [EnumMember(Value = "ES")]
        ES = 32,

        /// Goiás
        [EnumMember(Value = "GO")]
        GO = 52,

        /// Maranhão
        [EnumMember(Value = "MA")]
        MA = 21,

        /// Mato Grosso
        [EnumMember(Value = "MT")]
        MT = 51,

        /// Mato Grosso do Sul
        [EnumMember(Value = "MS")]
        MS = 50,

        /// Minas Gerais
        [EnumMember(Value = "MG")]
        MG = 31,

        /// Pará
        [EnumMember(Value = "PA")]
        PA = 15,

        /// Paraíba
        [EnumMember(Value = "PB")]
        PB = 25,

        /// Paraná
        [EnumMember(Value = "PR")]
        PR = 41,

        /// Pernambuco
        [EnumMember(Value = "PE")]
        PE = 26,

        /// Piauí
        [EnumMember(Value = "PI")]
        PI = 22,

        /// Rio de Janeiro
        [EnumMember(Value = "RJ")]
        RJ = 33,

        /// Rio Grande do Norte
        [EnumMember(Value = "RN")]
        RN = 24,

        /// Rio Grande do Sul
        [EnumMember(Value = "RS")]
        RS = 43,

        /// Rondônia
        [EnumMember(Value = "RO")]
        RO = 11,

        /// Roraima
        [EnumMember(Value = "RR")]
        RR = 14,

        /// Santa Catarina
        [EnumMember(Value = "SC")]
        SC = 42,

        /// São Paulo
        [EnumMember(Value = "SP")]
        SP = 35,

        /// Sergipe
        [EnumMember(Value = "SE")]
        SE = 28,

        /// Tocantins
        [EnumMember(Value = "TO")]
        TO = 17,

        /// Exterior
        [EnumMember(Value = "EX")]
        EX = 99
    }
}
