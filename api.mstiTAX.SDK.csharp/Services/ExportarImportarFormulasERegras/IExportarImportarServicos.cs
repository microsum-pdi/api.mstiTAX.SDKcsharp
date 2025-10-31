using api.mstiTAX.SDK.csharp.ViewModels;
using api.mstiTAX.SDK.csharp.ViewModels.Exportar;
using Microsoft.AspNetCore.Http;
using System.Threading.Tasks;

namespace api.mstiTAX.SDK.csharp.Services.ExportarImportarFormulasERegras
{
    public interface IExportarImportarServicos
    {
        /// <summary>
        /// Exporta regras e fórmulas com base nos IDs fornecidos no payload.
        /// </summary>
        Task<TaxResultVM<string>> Exportar(ExportacaoPayloadVM payload);

        /// <summary>
        /// Importa regras e fórmulas a partir de um stream de arquivo.
        /// </summary>
        Task<TaxResultVM<string>> Importar(IFormFile fileStream);
    }
}
