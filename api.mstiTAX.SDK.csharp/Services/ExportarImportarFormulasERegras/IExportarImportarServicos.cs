﻿using api.mstiTAX.SDK.csharp.ViewModels;
using api.mstiTAX.SDK.csharp.ViewModels.Exportar;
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
        /// Exporta regras da NF-e com base nos IDs fornecidos no payload.
        /// </summary>
        Task<TaxResultVM<string>> ExportarRegrasNFe(ExportacaoPayloadVM payload);        
        
        /// <summary>
        /// Exporta regras da NFC-e com base nos IDs fornecidos no payload.
        /// </summary>
        Task<TaxResultVM<string>> ExportarRegrasNFCe(ExportacaoPayloadVM payload);        
        
        /// <summary>
        /// Exporta regras da NFS-e com base nos IDs fornecidos no payload.
        /// </summary>
        Task<TaxResultVM<string>> ExportarRegrasNFSe(ExportacaoPayloadVM payload);        
        
        /// <summary>
        /// Exporta fórmulas com base nos IDs fornecidos no payload.
        /// </summary>
        Task<TaxResultVM<string>> ExportarFormulas(ExportacaoPayloadVM payload);        

        /// <summary>
        /// Importa regras e fórmulas a partir de um array de bytes
        /// </summary>
        Task<TaxResultVM<string>> Importar(byte[] conteudoArquivo);
    }
}
