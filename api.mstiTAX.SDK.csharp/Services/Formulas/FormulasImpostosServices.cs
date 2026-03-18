using api.mstiTAX.SDK.csharp.Enums;
using api.mstiTAX.SDK.csharp.Extensions;
using api.mstiTAX.SDK.csharp.Interfaces.Formulas;
using api.mstiTAX.SDK.csharp.ViewModels;
using api.mstiTAX.SDK.csharp.ViewModels.Config;
using api.mstiTAX.SDK.csharp.ViewModels.Formulas;
using Newtonsoft.Json;
using System;
using System.Net.Http;
using System.Threading.Tasks;

namespace api.mstiTAX.SDK.csharp.Services.Formulas
{
    public class FormulasImpostosServices : GenericServices, IFormulasImpostosServices
    {

        private ConfigAmbienteSDK configAmbienteSDK;

        public FormulasImpostosServices(ConfigAmbienteSDK configAmbienteSDK) : base(configAmbienteSDK)
        {
            this.configAmbienteSDK = configAmbienteSDK;
        }

        /// <summary>
        /// Cadastra uma nova fórmula de cálculo de imposto
        /// </summary>
        /// <returns></returns>
        public async Task<TaxResultVM<FormulaImpostoVM>> Incluir(FormulaImpostoVM formula)
        {
            string url = configAmbienteSDK.URL + "/tax/api/formulas";

            TaxResultVM<FormulaImpostoVM> result = new TaxResultVM<FormulaImpostoVM>();

            try
            {
                HttpResponseMessage response = await ExecutaPost(formula, url);

                var resposta = JsonConvert.DeserializeObject<TaxResultVM<FormulaImpostoVM>>(await response.Content.ReadAsStringAsync());

                if (resposta == null)
                {
                    result
                        .WithStatusCode(TaxEHttpStatusCode.BadRequest)
                        .WithMessage("Erro ao incluir Fórmula.");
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
                DetalheErro += "Erro ao incluir Fórmula." + " - " + ex.TaxGetAllInnerExceptionMessages() + "\n";
                DetalheErro += "Url: " + url + "\n";

                throw new Exception(DetalheErro);
            }
        }

        /// <summary>
        /// Duplica uma fórmula de cálculo de imposto
        /// </summary>
        /// <returns></returns>
        public async Task<TaxResultVM<FormulaImpostoVM>> Duplicar(string id)
        {
            string url = configAmbienteSDK.URL + "/tax/api/formulas/" + id + "/duplicar";

            TaxResultVM<FormulaImpostoVM> result = new TaxResultVM<FormulaImpostoVM>();

            try
            {
                HttpResponseMessage response = await ExecutaPost("", url);

                var resposta = JsonConvert.DeserializeObject<TaxResultVM<FormulaImpostoVM>>(await response.Content.ReadAsStringAsync());

                if (resposta == null)
                {
                    result
                        .WithStatusCode(TaxEHttpStatusCode.BadRequest)
                        .WithMessage("Erro ao duplicar Fórmula.");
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
                DetalheErro += "Erro ao duplicar Fórmula." + " - " + ex.TaxGetAllInnerExceptionMessages() + "\n";
                DetalheErro += "Url: " + url + "\n";

                throw new Exception(DetalheErro);
            }
        }

        /// <summary>
        /// Atualiza uma fórmula de cálculo de imposto
        /// </summary>
        /// <returns></returns>
        public async Task<TaxResultVM<FormulaImpostoVM>> Atualizar(FormulaImpostoVM formula)
        {
            string url = configAmbienteSDK.URL + "/tax/api/formulas";

            TaxResultVM<FormulaImpostoVM> result = new TaxResultVM<FormulaImpostoVM>();

            try
            {
                HttpResponseMessage response = await ExecutaPut(formula, url);

                var resposta = JsonConvert.DeserializeObject<TaxResultVM<FormulaImpostoVM>>(await response.Content.ReadAsStringAsync());

                if (resposta == null)
                {
                    result
                        .WithStatusCode(TaxEHttpStatusCode.BadRequest)
                        .WithMessage("Erro ao atualizar Fórmula.");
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
                DetalheErro += "Erro ao atualizar Fórmula." + " - " + ex.TaxGetAllInnerExceptionMessages() + "\n";
                DetalheErro += "Url: " + url + "\n";

                throw new Exception(DetalheErro);
            }

        }

        /// <summary>
        /// Apaga uma fórmula específica
        /// </summary>
        /// <returns></returns>
        public async Task<TaxResultVM<string>> Delete(string id)
        {
            string url = configAmbienteSDK.URL + "/tax/api/formulas/" + id;

            TaxResultVM<string> result = new TaxResultVM<string>();

            try
            {
                HttpResponseMessage response = await ExecutaDelete(url);

                var resposta = JsonConvert.DeserializeObject<TaxResultVM<string>>(await response.Content.ReadAsStringAsync());

                if (resposta == null)
                {
                    result
                        .WithStatusCode(TaxEHttpStatusCode.BadRequest)
                        .WithMessage("Erro ao excluir Fórmula.");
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
                DetalheErro += "Erro ao excluir Fórmula." + " - " + ex.TaxGetAllInnerExceptionMessages() + "\n";
                DetalheErro += "Url: " + url + "\n";

                throw new Exception(DetalheErro);
            }
        }

        /// <summary>
        /// Obtem todas as fórmulas de impostos cadastradas
        /// </summary>
        /// <returns></returns>
        public async Task<TaxResultVM<FormulaImpostoVM>> GetById(string id)
        {
            string url = configAmbienteSDK.URL + "/tax/api/formulas/" + id;

            TaxResultVM<FormulaImpostoVM> result = new TaxResultVM<FormulaImpostoVM>();

            try
            {
                HttpResponseMessage response = await ExecutaGet(url);

                var resposta = JsonConvert.DeserializeObject<TaxResultVM<FormulaImpostoVM>>(await response.Content.ReadAsStringAsync());

                if (resposta == null)
                {
                    result
                        .WithStatusCode(TaxEHttpStatusCode.BadRequest)
                        .WithMessage("Não foi possível obter a Fórmula pelo id.");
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
                DetalheErro += "Erro ao obter a Fórmula pelo id." + " - " + ex.TaxGetAllInnerExceptionMessages() + "\n";
                DetalheErro += "Url: " + url + "\n";

                throw new Exception(DetalheErro);
            }
        }

        /// <summary>
        /// Obtem todas as fórmulas de impostos cadastradas
        /// </summary>
        /// <returns></returns>
        public async Task<TaxResultVM<FormulaImpostoVM>> GetAll(int limit = 100, int skip = 0, string filter = "")
        {
            string url = $"{configAmbienteSDK.URL}/tax/api/formulas?$limit={limit}&skip={skip}";

            if (filter != null) url += "&filter=" + filter;

            TaxResultVM<FormulaImpostoVM> result = new TaxResultVM<FormulaImpostoVM>();

            try
            {
                HttpResponseMessage response = await ExecutaGet(url);

                var resposta = JsonConvert.DeserializeObject<TaxResultVM<FormulaImpostoVM>>(await response.Content.ReadAsStringAsync());

                if (resposta == null)
                {
                    result
                        .WithStatusCode(TaxEHttpStatusCode.BadRequest)
                        .WithMessage("Erro ao buscar as fórmulas.");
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
                DetalheErro += "Erro ao buscar as fórmulas." + " - " + ex.TaxGetAllInnerExceptionMessages() + "\n";
                DetalheErro += "Url: " + url + "\n";

                throw new Exception(DetalheErro);
            }
        }        

        /// <summary>
        /// Obtem todas as fórmulas de impostos cadastradas
        /// </summary>
        /// <returns></returns>
        public async Task<TaxResultVM<FormulaImpostoVM>> GetAllPadrao(int limit = 100, int skip = 0, string filter = null, string padrao = null)
        {
            string url = $"{configAmbienteSDK.URL}/tax/api/formulas?$limit={limit}&skip={skip}";

            if (filter != null) url += "&filter=" + filter;
            if (padrao != null) url += "&padrao=" + padrao;

            var result = new TaxResultVM<FormulaImpostoVM>();

            try
            {
                HttpResponseMessage response = await ExecutaGet(url);
                var resposta = JsonConvert.DeserializeObject<TaxResultVM<FormulaImpostoVM>>(await response.Content.ReadAsStringAsync());

                if (resposta == null)
                {
                    result.WithStatusCode(TaxEHttpStatusCode.BadRequest)
                          .WithMessage("Erro ao buscar as fórmulas.");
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
                DetalheErro += "Erro ao buscar as fórmulas." + " - " + ex.TaxGetAllInnerExceptionMessages() + "\n";
                DetalheErro += "Url: " + url + "\n";

                throw new Exception(DetalheErro);
            }
        }        

        /// <summary>
        /// Exclui todas as fórmulas padrões
        /// </summary>
        /// <returns></returns>
        public async Task<TaxResultVM<string>> ExcluirFormulasPadroes()
        {
            string url = configAmbienteSDK.URL + "/tax/api/formulas/padroes/excluirtodas";
            TaxResultVM<string> result = new TaxResultVM<string>();

            try
            {
                HttpResponseMessage response = await ExecutaDelete(url);

                var resposta = JsonConvert.DeserializeObject<TaxResultVM<string>>(await response.Content.ReadAsStringAsync());

                if (resposta == null)
                {
                    result
                        .WithStatusCode(TaxEHttpStatusCode.BadRequest)
                        .WithMessage("Erro ao excluir fórmulas padrões");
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
                DetalheErro += "Erro ao excluir fórmulas padrões." + " - " + ex.TaxGetAllInnerExceptionMessages() + "\n";
                DetalheErro += "Url: " + url + "\n";

                throw new Exception(DetalheErro);
            }
        }
    }
}
