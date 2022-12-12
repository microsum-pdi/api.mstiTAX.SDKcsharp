using MessagePack;

namespace api.mstiTAX.SDK.csharp.Services.Shared.ViewModels.Output
{

    [MessagePackObject]
    public class CenarioFiscalMP
    {
        [Key(0)]
        public EntidadeComercialMP Emitente { get; set; }

        [Key(1)]
        public EntidadeComercialMP Destinatario { get; set; }

        [Key(2)]
        public int? FinNFe { get; set; }

        [Key(3)]
        public int? Destinacao { get; set; }

        [Key(4)]
        public int? LocalDestinacao { get; set; }

        [Key(5)]
        public int? Operacao { get; set; }

        [Key(6)]
        public string OperacaoInternacional { get; set; }

        [Key(7)]
        public List<CampoAdicionalMP> CamposAdicionais { get; set; }

    }
}
