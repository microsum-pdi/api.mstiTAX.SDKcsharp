using api.mstiTAX.SDK.csharp.Enums;
using api.mstiTAX.SDK.csharp.Extensions;
using api.mstiTAX.SDK.csharp.Interfaces.NFe;
using api.mstiTAX.SDK.csharp.ViewModels;
using api.mstiTAX.SDK.csharp.ViewModels.Config;
using api.mstiTAX.SDK.csharp.ViewModels.Shared;
using Newtonsoft.Json;

namespace api.mstiTAX.SDK.csharp.Services.NFe
{
    public class NFeRegrasFiscaisServices: GenericServices, INFeRegrasFiscaisServices
    {
        private ConfigAmbienteSDK configAmbienteSDK;

        public NFeRegrasFiscaisServices(ConfigAmbienteSDK configAmbienteSDK): base(configAmbienteSDK)
        {
            this.configAmbienteSDK = configAmbienteSDK;
        }

        /// <summary>
        /// Cadastra uma nova fórmula de cálculo de imposto.
        /// </summary>
        /// <returns></returns>
        public async Task<TaxResultVM<RegraFiscalVM>> Incluir(RegraFiscalVM regra)
        {
            string url = configAmbienteSDK.URL + "/api/nfe/regrasfiscais";

            TaxResultVM<RegraFiscalVM> result = new();

            try
            {
                HttpResponseMessage response = await ExecutaPost(regra, url);

                var resposta = JsonConvert.DeserializeObject<TaxResultVM<RegraFiscalVM>>(await response.Content.ReadAsStringAsync());

                if (resposta == null)
                {
                    result
                        .WithStatusCode(TaxEHttpStatusCode.BadRequest)
                        .WithMessage("Erro ao incluir Regra Fiscal para a NF-e.");
                }
                else
                {
                    result = resposta;
                }

                return result;
            }
            catch(Exception ex)
            {
                string DetalheErro = "";
                DetalheErro += "Erro ao cadastrar uma nova Regra Fiscal para a NF-e." + " - " + ex.GetAllInnerExceptionsMessage() + "\n";
                DetalheErro += "Url: " + url + "\n";

                throw new Exception(DetalheErro);
            }
        }

        /// <summary>
        /// Duplica uma fórmula de cálculo de imposto.
        /// </summary>
        /// <returns></returns>
        public async Task<TaxResultVM<RegraFiscalVM>> Duplicar(string id)
        {
            string url = configAmbienteSDK.URL + "/api/nfe/regrasfiscais/" + id + "/duplicar";

            TaxResultVM<RegraFiscalVM> result = new();

            try
            {
                HttpResponseMessage response = await ExecutaPost("", url);

                var resposta = JsonConvert.DeserializeObject<TaxResultVM<RegraFiscalVM>>(await response.Content.ReadAsStringAsync());

                if (resposta == null)
                {
                    result
                        .WithStatusCode(TaxEHttpStatusCode.BadRequest)
                        .WithMessage("Erro ao duplicar Regra Fiscal para a NF-e.");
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
                DetalheErro += "Erro ao duplicar uma Regra Fiscal para a NF-e." + " - " + ex.GetAllInnerExceptionsMessage() + "\n";
                DetalheErro += "Url: " + url + "\n";

                throw new Exception(DetalheErro);
            }
        }

        /// <summary>
        /// Atualiza uma fórmula de cálculo de imposto.
        /// </summary>
        /// <returns></returns>
        public async Task<TaxResultVM<RegraFiscalVM>> Atualizar(RegraFiscalVM regra)
        {
            string url = configAmbienteSDK.URL + "/api/nfe/regrasfiscais";

            TaxResultVM<RegraFiscalVM> result = new();

            try
            {
                HttpResponseMessage response = await ExecutaPut(regra, url);

                var resposta = JsonConvert.DeserializeObject<TaxResultVM<RegraFiscalVM>>(await response.Content.ReadAsStringAsync());

                if (resposta == null)
                {
                    result
                        .WithStatusCode(TaxEHttpStatusCode.BadRequest)
                        .WithMessage("Erro ao atualizar Regra Fiscal para a NF-e.");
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
                DetalheErro += "Erro ao atualizar uma Regra Fiscal para a NF-e." + " - " + ex.GetAllInnerExceptionsMessage() + "\n";
                DetalheErro += "Url: " + url + "\n";

                throw new Exception(DetalheErro);
            }
        }

        /// <summary>
        /// Apaga uma fórmula específica.
        /// </summary>
        /// <returns></returns>
        public async Task<TaxResultVM<string>> Delete(string id)
        {
            string url = configAmbienteSDK.URL + "/api/nfe/regrasfiscais/" + id;
            TaxResultVM<string> result = new();

            try
            {
                HttpResponseMessage response = await ExecutaDelete(url);

                var resposta = JsonConvert.DeserializeObject<TaxResultVM<string>>(await response.Content.ReadAsStringAsync());

                if (resposta == null)
                {
                    result
                        .WithStatusCode(TaxEHttpStatusCode.BadRequest)
                        .WithMessage("Erro ao deletar Regra Fiscal para a NF-e.");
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
                DetalheErro += "Erro ao deletar uma Regra Fiscal para a NF-e." + " - " + ex.GetAllInnerExceptionsMessage() + "\n";
                DetalheErro += "Url: " + url + "\n";

                throw new Exception(DetalheErro);
            }
        }

        /// <summary>
        /// Obtem uma regra fiscal da NF-e, através do id do documento
        /// </summary>
        /// <returns></returns>
        public async Task<TaxResultVM<RegraFiscalVM>> GetById(string id)
        {
            string url = configAmbienteSDK.URL + "/api/nfe/regrasfiscais/" + id;

            TaxResultVM<RegraFiscalVM> result = new();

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
                DetalheErro += "Erro ao obter a Regra Fiscal pelo id." + " - " + ex.GetAllInnerExceptionsMessage() + "\n";
                DetalheErro += "Url: " + url + "\n";

                throw new Exception(DetalheErro);
            }
        }

        public async Task<TaxResultVM<RegraFiscalVM>> GetAll(RegraFiscalFiltroVM filtro)
        {
            string queryString = filtro.ToQueryString();
            //string url = configAmbienteSDK.URL + "/api/nfe/regrasfiscais?$limit=" + limit + "&skip=" + skip;
            string url = configAmbienteSDK.URL + "/api/nfe/regrasfiscais?"+ queryString;
            
            TaxResultVM<RegraFiscalVM> result = new();

            try
            {
                HttpResponseMessage response = await ExecutaGet(url);

                var resposta = JsonConvert.DeserializeObject<TaxResultVM<RegraFiscalVM>>(await response.Content.ReadAsStringAsync());

                if (resposta == null)
                {
                    result
                        .WithStatusCode(TaxEHttpStatusCode.BadRequest)
                        .WithMessage("Erro ao buscar as Regras Fiscais da NF-e.");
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
                DetalheErro += "Erro ao buscar as Regras Fiscais da NF-e." + " - " + ex.GetAllInnerExceptionsMessage() + "\n";
                DetalheErro += "Url: " + url + "\n";

                throw new Exception(DetalheErro);
            }
        }

        ///// <summary>
        ///// Obtem todas as fórmulas de impostos cadastradas.
        ///// </summary>
        ///// <returns></returns>
        //public async Task<TaxResultVM<RegraFiscalVM>> GetAll(int limit = 100, int skip = 0, string filter = "")
        //{
        //    string url = configAmbienteSDK.URL + "/api/nfe/regrasfiscais?$limit=" + limit + "&skip=" + skip;

        //    if (filter != null)
        //    {
        //        url += "&filter=" + filter;
        //    }
        //    TaxResultVM<RegraFiscalVM> result = new();

        //    try
        //    {
        //        HttpResponseMessage response = await ExecutaGet(url);

        //        var resposta = JsonConvert.DeserializeObject<TaxResultVM<RegraFiscalVM>>(await response.Content.ReadAsStringAsync());

        //        if (resposta == null)
        //        {
        //            result
        //                .WithStatusCode(TaxEHttpStatusCode.BadRequest)
        //                .WithMessage("Erro ao buscar as Regras Fiscais da NF-e.");
        //        }
        //        else
        //        {
        //            result = resposta;
        //        }

        //        return result;

        //    }
        //    catch (Exception ex)
        //    {
        //        string DetalheErro = "";
        //        DetalheErro += "Erro ao buscar as Regras Fiscais da NF-e." + " - " + ex.GetAllInnerExceptionsMessage() + "\n";
        //        DetalheErro += "Url: " + url + "\n";

        //        throw new Exception(DetalheErro);
        //    }
        //}

        /// <summary>
        /// Executa a carga inicial de regras, com todas as regras padrões.
        /// </summary>
        /// <param name="regra"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public async Task<TaxResultVM<string>> IncluirRegrasPadroes() 
        {
            string url = configAmbienteSDK.URL + "/api/nfe/regrasfiscais/padroes/cargainicial";

            TaxResultVM<string> result = new();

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
                DetalheErro += "Erro ao incluir regras padrões." + " - " + ex.GetAllInnerExceptionsMessage() + "\n";
                DetalheErro += "Url: " + url + "\n";

                throw new Exception(DetalheErro);
            }

        }

        /// <summary>
        /// Exclui todas as regras padrões da NF-e.
        /// </summary>
        /// <param name="regra"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public async Task<TaxResultVM<string>> ExcluirRegrasPadroes()
        {
            string url = configAmbienteSDK.URL + "/api/nfe/regrasfiscais/padroes/excluirtodas";

            TaxResultVM<string> result = new();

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
                DetalheErro += "Erro ao excluir regras padrões." + " - " + ex.GetAllInnerExceptionsMessage() + "\n";
                DetalheErro += "Url: " + url + "\n";

                throw new Exception(DetalheErro);
            }
        }

        public Task<TaxResultVM<RegraFiscalVM>> GetAll(int limit = 100, int skip = 0, string filter = "")
        {
            throw new NotImplementedException();
        }
    }
}
