using System.Collections.Generic;

namespace api.mstiTAX.SDK.csharp.ViewModels.Exportar
{
    public class ExportacaoItemVM
    {
        public string Nome { get; set; }

        public string Conteudo { get; set; }
    }

    public class ExportacaoResultadoVM
    {
        public List<ExportacaoItemVM> RegrasNFe { get; set; }

        public List<ExportacaoItemVM> RegrasNFCe { get; set; }

        public List<ExportacaoItemVM> RegrasNFSe { get; set; }

        public List<ExportacaoItemVM> Formulas { get; set; }
    }
}
