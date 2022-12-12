using api.mstiTAX.SDK.csharp.Enums;
using MessagePack;

namespace api.mstiTAX.SDK.csharp.Services.Shared.ViewModels.Output
{
    [MessagePackObject]
    public class CampoAdicionalMP
    {
        [Key(0)]
        public string Campo { get; set; }

        [Key(1)]
        public ETipoDados Tipo { get; set; }

        [Key(2)]
        public string Valor { get; set; }
    }
}
