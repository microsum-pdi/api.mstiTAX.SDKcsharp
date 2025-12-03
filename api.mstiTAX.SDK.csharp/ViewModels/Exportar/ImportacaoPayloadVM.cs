using System.Collections.Generic;

namespace api.mstiTAX.SDK.csharp.ViewModels.Exportar
{
    public class ImportacaoPayloadVM
    {
        public List<EstruturaImportacaoRegras_E_Formulas> RegrasNFe { get; set; }

        public List<EstruturaImportacaoRegras_E_Formulas> RegrasNFCe { get; set; }
        
        public List<EstruturaImportacaoRegras_E_Formulas> RegrasNFSe { get; set; }

        public List<EstruturaImportacaoRegras_E_Formulas> Formulas { get; set; }
    }

    public class EstruturaImportacaoRegras_E_Formulas {
        public string Nome { get; set; }

        public string Conteudo { get; set; }
    }   
}
