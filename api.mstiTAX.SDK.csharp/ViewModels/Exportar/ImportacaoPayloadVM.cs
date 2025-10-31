using System.Collections.Generic;

namespace api.mstiTAX.SDK.csharp.ViewModels.Exportar
{
    public class ImportacaoPayloadVM
    {
        public List<RegrasNFe> RegrasNFe { get; set; }

        public List<RegrasNFCe> RegrasNFCe { get; set; }

        public List<Formula> Formulas { get; set; }
    }

    public class Formula
    {
        public string Nome { get; set; }

        public string Conteudo { get; set; }
    }

    public class RegrasNFCe
    {
        public string Nome { get; set; }

        public string Conteudo { get; set; }
    }

    public class RegrasNFe
    {
        public string Nome { get; set; }

        public string Conteudo { get; set; }
    }
}
