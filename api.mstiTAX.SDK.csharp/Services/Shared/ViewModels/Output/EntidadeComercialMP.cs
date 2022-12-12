using api.mstiTAX.SDK.csharp.Enums;
using MessagePack;

namespace api.mstiTAX.SDK.csharp.Services.Shared.ViewModels.Output
{
    [MessagePackObject]
    public class EntidadeComercialMP
    {
        [Key(0)]
        public EUF? UF { get; set; }

        [Key(1)]
        public string ContribuinteICMS { get; set; }

        [Key(2)]
        public int? RegimeTributario { get; set; }

        [Key(3)]
        public string LucroRealCumulativo { get; set; }

        [Key(4)]
        public string LucroRealNaoCumulativo { get; set; }

        [Key(5)]
        public string IndustrialOuEquiparado { get; set; }

        [Key(6)]
        public int? IndIEDest { get; set; }

        [Key(7)]
        public decimal? pCredSN { get; set; }

        [Key(8)]
        public List<CampoAdicionalMP> CamposAdicionais { get; set; }
    }
}
