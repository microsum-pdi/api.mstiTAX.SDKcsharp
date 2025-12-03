using api.mstiTAX.SDK.csharp.Enums;
using api.mstiTAX.SDK.csharp.Extensions;
using api.mstiTAX.SDK.csharp.Interfaces;
using api.mstiTAX.SDK.csharp.ViewModels;
using api.mstiTAX.SDK.csharp.ViewModels.Config;
using api.mstiTAX.SDK.csharp.ViewModels.NFSe;
using api.mstiTAX.SDK.csharp.ViewModels.Shared;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System;
using System.Net.Http;
using System.Threading.Tasks;

namespace api.mstiTAX.SDK.csharp.Services.NFSe
{
    public class NFSeRegrasFiscaisServices : GenericServices, INFSeRegrasFiscaisServices
    {
        private ConfigAmbienteSDK configAmbienteSDK;

        public NFSeRegrasFiscaisServices(ConfigAmbienteSDK configAmbienteSDK) : base(configAmbienteSDK)
        {
            this.configAmbienteSDK = configAmbienteSDK;
        }

        /// <summary>
        /// Cadastra uma nova regra fiscal para a NFS-e.
        /// </summary>
        /// <param name="regra"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public async Task<TaxResultVM<RegraFiscalNFSeVM>> Incluir([FromBody] RegraFiscalNFSeVM regra)
        {
            string url = configAmbienteSDK.URL + "/api/tax/nfse/regrasfiscais";
            TaxResultVM<RegraFiscalNFSeVM> result = new TaxResultVM<RegraFiscalNFSeVM>();

            try
            {
                HttpResponseMessage response = await ExecutaPost(regra, url);

                var resposta = JsonConvert.DeserializeObject<TaxResultVM<RegraFiscalNFSeVM>>(await response.Content.ReadAsStringAsync());

                if (resposta == null)
                {
                    result
                        .WithStatusCode(TaxEHttpStatusCode.BadRequest)
                        .WithMessage("Erro ao incluir Regra Fiscal para a NFS-e.");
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
                DetalheErro += "Erro ao cadastrar uma nova Regra Fiscal para a NFS-e." + " - " + ex.TaxGetAllInnerExceptionMessages() + "\n";
                DetalheErro += "Url: " + url + "\n";

                throw new Exception(DetalheErro);
            }
        }

        /// <summary>
        /// Duplica uma regra fiscal para a NFS-e.
        /// </summary>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public async Task<TaxResultVM<RegraFiscalNFSeVM>> Duplicar(string id)
        {
            string url = configAmbienteSDK.URL + "/api/tax/nfse/regrasfiscais/" + id + "/duplicar";

            TaxResultVM<RegraFiscalNFSeVM> result = new TaxResultVM<RegraFiscalNFSeVM>();

            try
            {
                HttpResponseMessage response = await ExecutaPost("", url);

                var resposta = JsonConvert.DeserializeObject<TaxResultVM<RegraFiscalNFSeVM>>(await response.Content.ReadAsStringAsync());

                if (resposta == null)
                {
                    result
                        .WithStatusCode(TaxEHttpStatusCode.BadRequest)
                        .WithMessage("Erro ao duplicar Regra Fiscal para a NFS-e.");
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
                DetalheErro += "Erro ao duplicar uma Regra Fiscal para a NFS-e." + " - " + ex.TaxGetAllInnerExceptionMessages() + "\n";
                DetalheErro += "Url: " + url + "\n";

                throw new Exception(DetalheErro);
            }
        }

        /// <summary>
        /// Atualiza uma regra fiscal da NFS-e.
        /// </summary>
        /// <param name="regra"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public async Task<TaxResultVM<RegraFiscalNFSeVM>> Atualizar([FromBody] RegraFiscalNFSeVM regra)
        {
            string url = configAmbienteSDK.URL + "/api/tax/nfse/regrasfiscais";

            TaxResultVM<RegraFiscalNFSeVM> result = new TaxResultVM<RegraFiscalNFSeVM>();

            try
            {
                HttpResponseMessage response = await ExecutaPut(regra, url);

                var resposta = JsonConvert.DeserializeObject<TaxResultVM<RegraFiscalNFSeVM>>(await response.Content.ReadAsStringAsync());

                if (resposta == null)
                {
                    result
                        .WithStatusCode(TaxEHttpStatusCode.BadRequest)
                        .WithMessage("Erro ao atualizar Regra Fiscal para a NFS-e.");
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
                DetalheErro += "Erro ao atualizar uma Regra Fiscal para a NFS-e." + " - " + ex.TaxGetAllInnerExceptionMessages() + "\n";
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
            string url = configAmbienteSDK.URL + "/api/tax/nfse/regrasfiscais/" + id;

            TaxResultVM<string> result = new TaxResultVM<string>();

            try
            {
                HttpResponseMessage response = await ExecutaDelete(url);

                var resposta = JsonConvert.DeserializeObject<TaxResultVM<string>>(await response.Content.ReadAsStringAsync());

                if (resposta == null)
                {
                    result
                        .WithStatusCode(TaxEHttpStatusCode.BadRequest)
                        .WithMessage("Erro ao deletar Regra Fiscal para a NFS-e.");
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
                DetalheErro += "Erro ao deletar uma Regra Fiscal para a NFS-e." + " - " + ex.TaxGetAllInnerExceptionMessages() + "\n";
                DetalheErro += "Url: " + url + "\n";

                throw new Exception(DetalheErro);
            }
        }

        /// <summary>
        /// Obtem uma regra fiscal da NFS-e, através do id do documento.
        /// </summary>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public async Task<TaxResultVM<RegraFiscalNFSeVM>> GetById(string id)
        {
            string url = configAmbienteSDK.URL + "/api/tax/nfse/regrasfiscais/" + id;

            TaxResultVM<RegraFiscalNFSeVM> result = new TaxResultVM<RegraFiscalNFSeVM>();

            try
            {
                HttpResponseMessage response = await ExecutaGet(url);

                var resposta = JsonConvert.DeserializeObject<TaxResultVM<RegraFiscalNFSeVM>>(await response.Content.ReadAsStringAsync());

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

        public async Task<TaxResultVM<RegraFiscalNFSeVM>> GetAll(RegraFiscalFiltroVM filtro)
        {
            string queryString = filtro?.ToQueryString();

            string url = configAmbienteSDK.URL + "/api/tax/nfse/regrasfiscais?" + queryString;

            TaxResultVM<RegraFiscalNFSeVM> result = new TaxResultVM<RegraFiscalNFSeVM>();

            try
            {
                HttpResponseMessage response = await ExecutaGet(url);

                var resposta = JsonConvert.DeserializeObject<TaxResultVM<RegraFiscalNFSeVM>>(await response.Content.ReadAsStringAsync());

                if (resposta == null)
                {
                    result
                        .WithStatusCode(TaxEHttpStatusCode.BadRequest)
                        .WithMessage("Erro ao buscar as Regras Fiscais da NFS-e.");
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
                DetalheErro += "Erro ao buscar as Regras Fiscais da NFS-e." + " - " + ex.TaxGetAllInnerExceptionMessages() + "\n";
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
            string url = configAmbienteSDK.URL + "/api/tax/nfse/regrasfiscais/padroes/cargainicial";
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
        /// Exclui todas as regras padrões da NFS-e.
        /// </summary>
        /// <param name="regra"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public async Task<TaxResultVM<string>> ExcluirRegrasPadroes()
        {
            string url = configAmbienteSDK.URL + "/api/tax/nfse/regrasfiscais/padroes/excluirtodas";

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

        public async Task<TaxResultVM<RegraFiscalNFSeVM>> GetAll(int limit = 100, int skip = 0, string filter = "")
        {
            string url = configAmbienteSDK.URL + "/api/tax/nfse/regrasfiscais";

            TaxResultVM<RegraFiscalNFSeVM> result = new TaxResultVM<RegraFiscalNFSeVM>();

            try
            {
                HttpResponseMessage response = await ExecutaGet(url);

                var resposta = JsonConvert.DeserializeObject<TaxResultVM<RegraFiscalNFSeVM>>(await response.Content.ReadAsStringAsync());

                if (resposta == null)
                {
                    result
                        .WithStatusCode(TaxEHttpStatusCode.BadRequest)
                        .WithMessage("Erro ao buscar as Regras Fiscais da NFS-e.");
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
                DetalheErro += "Erro ao buscar as Regras Fiscais da NFS-e." + " - " + ex.TaxGetAllInnerExceptionMessages() + "\n";
                DetalheErro += "Url: " + url + "\n";

                throw new Exception(DetalheErro);
            }
        }
    }
}
