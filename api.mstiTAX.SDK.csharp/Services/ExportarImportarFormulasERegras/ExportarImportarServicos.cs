using api.mstiTAX.SDK.csharp.Enums;
using api.mstiTAX.SDK.csharp.Extensions;
using api.mstiTAX.SDK.csharp.ViewModels;
using api.mstiTAX.SDK.csharp.ViewModels.Config;
using api.mstiTAX.SDK.csharp.ViewModels.Exportar;
using Newtonsoft.Json;
using System;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;

namespace api.mstiTAX.SDK.csharp.Services.ExportarImportarFormulasERegras
{
    public class ExportarImportarServicos : GenericServices, IExportarImportarServicos
    {
        private ConfigAmbienteSDK configAmbienteSDK;
        private readonly string OBRIGATORIO = "Obrigatório especificar os IDs das regras a serem exportadas";

        public ExportarImportarServicos(ConfigAmbienteSDK configAmbienteSDK) : base(configAmbienteSDK)
        {
            this.configAmbienteSDK = configAmbienteSDK;
        }

        public async Task<TaxResultVM<string>> ExportarRegrasNFe(ExportacaoPayloadVM payload)
        {
            if(!payload.RegrasNFe.Any()) 
                return new TaxResultVM<string>()
                    .WithStatusCode(TaxEHttpStatusCode.BadRequest)
                    .WithMessage(OBRIGATORIO);

            payload.RegrasNFCe = new string[] { "-1" };
            payload.RegrasNFSe = new string[] { "-1" };
            payload.Formulas   = new string[] { "-1" };

            return await Exportar(payload);
        }

        public async Task<TaxResultVM<string>> ExportarRegrasNFCe(ExportacaoPayloadVM payload)
        {
            if(!payload.RegrasNFCe.Any()) 
                return new TaxResultVM<string>()
                    .WithStatusCode(TaxEHttpStatusCode.BadRequest)
                    .WithMessage(OBRIGATORIO);

            payload.RegrasNFe  = new string[] { "-1" };
            payload.RegrasNFSe = new string[] { "-1" };
            payload.Formulas   = new string[] { "-1" };

            return await Exportar(payload);
        }

        public async Task<TaxResultVM<string>> ExportarRegrasNFSe(ExportacaoPayloadVM payload)
        {
            if(!payload.RegrasNFSe.Any()) 
                return new TaxResultVM<string>()
                    .WithStatusCode(TaxEHttpStatusCode.BadRequest)
                    .WithMessage(OBRIGATORIO);

            payload.RegrasNFe  = new string[] { "-1" };
            payload.RegrasNFCe = new string[] { "-1" };
            payload.Formulas   = new string[] { "-1" };

            return await Exportar(payload);
        }

        public async Task<TaxResultVM<string>> ExportarFormulas(ExportacaoPayloadVM payload)
        {
            if(!payload.Formulas.Any()) 
                return new TaxResultVM<string>()
                    .WithStatusCode(TaxEHttpStatusCode.BadRequest)
                    .WithMessage("Obrigatório especificar os IDs das fórmulas a serem exportadas");

            payload.RegrasNFe  = new string[] { "-1" };
            payload.RegrasNFCe = new string[] { "-1" };
            payload.RegrasNFSe = new string[] { "-1" };

            return await Exportar(payload);
        }

        public async Task<TaxResultVM<string>> Exportar(ExportacaoPayloadVM payload)
        {
            string url = configAmbienteSDK.URL + "/tax/api/exportar-regras-e-formulas";
 
            try
            {
                HttpResponseMessage response = await ExecutaPost(payload, url);
 
                if (response.IsSuccessStatusCode)
                {
                    var jsonString = await response.Content.ReadAsStringAsync();
                    return new TaxResultVM<string>().WithData(jsonString);
                }
                else
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    return new TaxResultVM<string>()
                        .WithStatusCode((TaxEHttpStatusCode)(int)response.StatusCode)
                        .WithMessage($"Erro ao exportar regras e fórmulas: {errorContent}");
                }
            }
            catch (Exception ex)
            {
                string DetalheErro = "";
                DetalheErro += "Erro ao exportar regras e fórmulas." + " - " + ex.TaxGetAllInnerExceptionMessages() + "\n";
                DetalheErro += "Url: " + url + "\n";

                throw new Exception(DetalheErro);
            }
        }

        public async Task<TaxResultVM<string>> Importar(byte[] conteudoArquivo)
        {
            string url = configAmbienteSDK.URL + "/tax/api/importar-regras-e-formulas/bytearray";

            try
            {
                HttpResponseMessage response = await ExecutaPost(conteudoArquivo, url);

                TaxResultVM<string> resultado = JsonConvert.DeserializeObject<TaxResultVM<string>>(await response.Content.ReadAsStringAsync());

                return resultado;
            }
            catch (Exception ex)
            {
                string DetalheErro = "";
                DetalheErro += "Erro ao importar regras e fórmulas via array de bytes." + " - " + ex.TaxGetAllInnerExceptionMessages() + "\n";
                DetalheErro += "Url: " + url + "\n";

                throw new Exception(DetalheErro);
            }
        }

        public async Task<TaxResultVM<string>> Importar(MultipartFormDataContent form)
        {
            string url = configAmbienteSDK.URL + "/tax/api/importar-regras-e-formulas";

            try
            {
                HttpResponseMessage response = await ExecutaPostMultiPartFormAsync(url, form);

                TaxResultVM<string> resultado = JsonConvert.DeserializeObject<TaxResultVM<string>>(await response.Content.ReadAsStringAsync());

                return resultado;
            }
            catch (Exception ex)
            {
                string DetalheErro = "";
                DetalheErro += "Erro ao importar regras e fórmulas via MultipartFormDataContent." + " - " + ex.TaxGetAllInnerExceptionMessages() + "\n";
                DetalheErro += "Url: " + url + "\n";

                throw new Exception(DetalheErro);
            }
        }
    }
}
