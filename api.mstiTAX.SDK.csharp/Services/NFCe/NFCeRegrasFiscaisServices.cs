using api.mstiTAX.SDK.csharp.Enums;
using api.mstiTAX.SDK.csharp.Extensions;
using api.mstiTAX.SDK.csharp.Interfaces;
using api.mstiTAX.SDK.csharp.ViewModels;
using api.mstiTAX.SDK.csharp.ViewModels.Config;
using api.mstiTAX.SDK.csharp.ViewModels.Shared;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System;
using System.Net.Http;
using System.Threading.Tasks;

namespace api.mstiTAX.SDK.csharp.Services.NFCe
{
    public class NFCeRegrasFiscaisServices : GenericServices, INFCeRegrasFiscaisServices
    {
        private ConfigAmbienteSDK configAmbienteSDK;

        public NFCeRegrasFiscaisServices(ConfigAmbienteSDK configAmbienteSDK) : base(configAmbienteSDK)
        {
            this.configAmbienteSDK = configAmbienteSDK;
        }

        /// <summary>
        /// Cadastra uma nova regra fiscal para a NFC-e.
        /// </summary>
        /// <param name="regra"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public async Task<TaxResultVM<RegraFiscalVM>> Incluir([FromBody] RegraFiscalVM regra)
        {
            string url = configAmbienteSDK.URL + "/api/tax/nfce/regrasfiscais";
            TaxResultVM<RegraFiscalVM> result = new TaxResultVM<RegraFiscalVM>();

            try
            {
                HttpResponseMessage response = await ExecutaPost(regra, url);

                var resposta = JsonConvert.DeserializeObject<TaxResultVM<RegraFiscalVM>>(await response.Content.ReadAsStringAsync());

                if (resposta == null)
                {
                    result
                        .WithStatusCode(TaxEHttpStatusCode.BadRequest)
                        .WithMessage("Erro ao incluir Regra Fiscal para a NFC-e.");
                }
                else
                {
                    result = resposta;
                }

                return result;
            }
            catch (Exception ex)
            {
                string DetalheErro = "";
                DetalheErro += "Erro ao cadastrar uma nova Regra Fiscal para a NFC-e." + " - " + ex.TaxGetAllInnerExceptionMessages() + "\n";
                DetalheErro += "Url: " + url + "\n";

                throw new Exception(DetalheErro);
            }
        }

        /// <summary>
        /// Duplica uma regra fiscal para a NFC-e.
        /// </summary>
        /// <param name="regra"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public async Task<TaxResultVM<RegraFiscalVM>> Duplicar(string id)
        {
            string url = configAmbienteSDK.URL + "/api/tax/nfce/regrasfiscais/" + id + "/duplicar";

            TaxResultVM<RegraFiscalVM> result = new TaxResultVM<RegraFiscalVM>();

            try
            {
                HttpResponseMessage response = await ExecutaPost("", url);

                var resposta = JsonConvert.DeserializeObject<TaxResultVM<RegraFiscalVM>>(await response.Content.ReadAsStringAsync());

                if (resposta == null)
                {
                    result
                        .WithStatusCode(TaxEHttpStatusCode.BadRequest)
                        .WithMessage("Erro ao duplicar Regra Fiscal para a NFC-e.");
                }
                else
                {
                    result = resposta;
                }

                return result;
            }
            catch (Exception ex)
            {
                string DetalheErro = "";
                DetalheErro += "Erro ao duplicar uma Regra Fiscal para a NFC-e." + " - " + ex.TaxGetAllInnerExceptionMessages() + "\n";
                DetalheErro += "Url: " + url + "\n";

                throw new Exception(DetalheErro);
            }
        }

        /// <summary>
        /// Atualiza uma regra fiscal da NFC-e.
        /// </summary>
        /// <param name="regra"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public async Task<TaxResultVM<RegraFiscalVM>> Atualizar([FromBody] RegraFiscalVM regra)
        {
            string url = configAmbienteSDK.URL + "/api/tax/nfce/regrasfiscais";

            TaxResultVM<RegraFiscalVM> result = new TaxResultVM<RegraFiscalVM>();

            try
            {
                HttpResponseMessage response = await ExecutaPut(regra, url);

                var resposta = JsonConvert.DeserializeObject<TaxResultVM<RegraFiscalVM>>(await response.Content.ReadAsStringAsync());

                if (resposta == null)
                {
                    result
                        .WithStatusCode(TaxEHttpStatusCode.BadRequest)
                        .WithMessage("Erro ao atualizar Regra Fiscal para a NFC-e.");
                }
                else
                {
                    result = resposta;
                }

                return result;
            }
            catch (Exception ex)
            {
                string DetalheErro = "";
                DetalheErro += "Erro ao atualizar uma Regra Fiscal para a NFC-e." + " - " + ex.TaxGetAllInnerExceptionMessages() + "\n";
                DetalheErro += "Url: " + url + "\n";

                throw new Exception(DetalheErro);
            }
        }

        /// <summary>
        /// Apaga uma regra específica.
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public async Task<TaxResultVM<string>> Delete(string id)
        {
            string url = configAmbienteSDK.URL + "/api/tax/nfce/regrasfiscais/" + id;

            TaxResultVM<string> result = new TaxResultVM<string>();

            try
            {
                HttpResponseMessage response = await ExecutaDelete(url);

                var resposta = JsonConvert.DeserializeObject<TaxResultVM<string>>(await response.Content.ReadAsStringAsync());

                if (resposta == null)
                {
                    result
                        .WithStatusCode(TaxEHttpStatusCode.BadRequest)
                        .WithMessage("Erro ao deletar Regra Fiscal para a NFC-e.");
                }
                else
                {
                    result = resposta;
                }

                return result;
            }
            catch (Exception ex)
            {
                string DetalheErro = "";
                DetalheErro += "Erro ao deletar uma Regra Fiscal para a NFC-e." + " - " + ex.TaxGetAllInnerExceptionMessages() + "\n";
                DetalheErro += "Url: " + url + "\n";

                throw new Exception(DetalheErro);
            }
        }

        /// <summary>
        /// Obtem uma regra fiscal da NFC-e, através do id do documento.
        /// </summary>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public async Task<TaxResultVM<RegraFiscalVM>> GetById(string id)
        {
            string url = configAmbienteSDK.URL + "/api/tax/nfce/regrasfiscais/" + id;

            TaxResultVM<RegraFiscalVM> result = new TaxResultVM<RegraFiscalVM>();

            try
            {
                HttpResponseMessage response = await ExecutaGet(url);

                var resposta = JsonConvert.DeserializeObject<TaxResultVM<RegraFiscalVM>>(await response.Content.ReadAsStringAsync());

                if (resposta == null)
                {
                    result
                        .WithStatusCode(TaxEHttpStatusCode.BadRequest)
                        .WithMessage("Não foi possível obter a Regra Fiscal pelo id.");
                }
                else
                {
                    result = resposta;
                }

                return result;
            }
            catch (Exception ex)
            {
                string DetalheErro = "";
                DetalheErro += "Erro ao obter a Regra Fiscal pelo id." + " - " + ex.TaxGetAllInnerExceptionMessages() + "\n";
                DetalheErro += "Url: " + url + "\n";

                throw new Exception(DetalheErro);
            }
        }

        public async Task<TaxResultVM<RegraFiscalVM>> GetAll(RegraFiscalFiltroVM filtro)
        {
            string queryString = filtro?.ToQueryString();

            string url = configAmbienteSDK.URL + "/api/tax/nfce/regrasfiscais?" + queryString;

            TaxResultVM<RegraFiscalVM> result = new TaxResultVM<RegraFiscalVM>();

            try
            {
                HttpResponseMessage response = await ExecutaGet(url);

                var resposta = JsonConvert.DeserializeObject<TaxResultVM<RegraFiscalVM>>(await response.Content.ReadAsStringAsync());

                if (resposta == null)
                {
                    result
                        .WithStatusCode(TaxEHttpStatusCode.BadRequest)
                        .WithMessage("Erro ao buscar as Regras Fiscais da NFC-e.");
                }
                else
                {
                    result = resposta;
                }

                return result;

            }
            catch (Exception ex)
            {
                string DetalheErro = "";
                DetalheErro += "Erro ao buscar as Regras Fiscais da NFC-e." + " - " + ex.TaxGetAllInnerExceptionMessages() + "\n";
                DetalheErro += "Url: " + url + "\n";

                throw new Exception(DetalheErro);
            }
        }

        /// <summary>
        /// Executa a carga inicial de regras, com todas as regras padrões.
        /// </summary>
        /// <param name="regra"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public async Task<TaxResultVM<string>> IncluirRegrasPadroes()
        {
            string url = configAmbienteSDK.URL + "/api/tax/nfce/regrasfiscais/padroes/cargainicial";
            TaxResultVM<string> result = new TaxResultVM<string>();

            try
            {
                HttpResponseMessage response = await ExecutaPut("", url);

                var resposta = JsonConvert.DeserializeObject<TaxResultVM<string>>(await response.Content.ReadAsStringAsync());

                if (resposta == null)
                {
                    result
                        .WithStatusCode(TaxEHttpStatusCode.BadRequest)
                        .WithMessage("Erro ao incluir regras padrões");
                }
                else
                {
                    result = resposta;
                }

                return result;
            }
            catch (Exception ex)
            {
                string DetalheErro = "";

                DetalheErro += "Erro ao incluir regras padrões." + " - " + ex.TaxGetAllInnerExceptionMessages() + "\n";
                DetalheErro += "Url: " + url + "\n";

                throw new Exception(DetalheErro);
            }

        }

        /// <summary>
        /// Exclui todas as regras padrões da NFC-e.
        /// </summary>
        /// <param name="regra"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public async Task<TaxResultVM<string>> ExcluirRegrasPadroes()
        {
            string url = configAmbienteSDK.URL + "/api/tax/nfce/regrasfiscais/padroes/excluirtodas";

            TaxResultVM<string> result = new TaxResultVM<string>();

            try
            {
                HttpResponseMessage response = await ExecutaDelete(url);

                var resposta = JsonConvert.DeserializeObject<TaxResultVM<string>>(await response.Content.ReadAsStringAsync());

                if (resposta == null)
                {
                    result
                        .WithStatusCode(TaxEHttpStatusCode.BadRequest)
                        .WithMessage("Erro ao excluir regras padrões");
                }
                else
                {
                    result = resposta;
                }

                return result;
            }
            catch (Exception ex)
            {
                string DetalheErro = "";
                DetalheErro += "Erro ao excluir regras padrões." + " - " + ex.TaxGetAllInnerExceptionMessages() + "\n";
                DetalheErro += "Url: " + url + "\n";

                throw new Exception(DetalheErro);
            }
        }

        public async Task<TaxResultVM<RegraFiscalVM>> GetAll(int limit = 100, int skip = 0, string filter = "")
        {
            string url = configAmbienteSDK.URL + "/api/tax/nfce/regrasfiscais";

            TaxResultVM<RegraFiscalVM> result = new TaxResultVM<RegraFiscalVM>();

            try
            {
                HttpResponseMessage response = await ExecutaGet(url);

                var resposta = JsonConvert.DeserializeObject<TaxResultVM<RegraFiscalVM>>(await response.Content.ReadAsStringAsync());

                if (resposta == null)
                {
                    result
                        .WithStatusCode(TaxEHttpStatusCode.BadRequest)
                        .WithMessage("Erro ao buscar as Regras Fiscais da NFC-e.");
                }
                else
                {
                    result = resposta;
                }

                return result;

            }
            catch (Exception ex)
            {
                string DetalheErro = "";
                DetalheErro += "Erro ao buscar as Regras Fiscais da NFC-e." + " - " + ex.TaxGetAllInnerExceptionMessages() + "\n";
                DetalheErro += "Url: " + url + "\n";

                throw new Exception(DetalheErro);
            }
        }
    }
}
