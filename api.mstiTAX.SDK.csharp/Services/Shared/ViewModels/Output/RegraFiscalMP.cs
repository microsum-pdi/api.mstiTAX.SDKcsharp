using api.mstiTAX.SDK.csharp.Enums;
using MessagePack;

namespace api.mstiTAX.SDK.csharp.Services.Shared.ViewModels.Output
{
    [MessagePackObject]
    public class RegraFiscalMP
    {
        [Key(0)]
        public string Id { get; set; }

        [Key(1)]
        public string Padrao { get; set; }

        [Key(2)]
        public ETipoRegra Tipo { get; set; }

        [Key(3)]
        public string Ativa { get; set; }

        [Key(4)]
        public string Descricao { get; set; }

        [Key(5)]
        public string EmbasamentoLegal { get; set; }

        [Key(6)]
        public DateTime? VigenciaInicio { get; set; }

        [Key(7)]
        public DateTime? VigenciaFim { get; set; }

        [Key(8)]
        public string Condicao { get; set; }

        [Key(9)]
        public CenarioFiscalMP CenarioFiscal { get; set; }

        [Key(10)]
        public ItemFiscalRegraMP ItemFiscal { get; set; }

        [Key(11)]
        public ICollection<ManipuladorMP> Manipuladores { get; set; }
    }

    [MessagePackObject]
    public class ItemFiscalRegraMP
    {
        [Key(0)]
        public string NCM { get; set; }
    }

    [MessagePackObject]
    public class ManipuladorMP
    {
        [Key(0)]
        public string Campo { get; set; }

        [Key(1)]
        public string Valor { get; set; }
    }
}
