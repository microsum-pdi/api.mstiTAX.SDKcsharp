using api.mstiTAX.SDK.csharp.Extensions;
using api.mstiTAX.SDK.csharp.Interfaces;
using api.mstiTAX.SDK.csharp.ViewModels;
using api.mstiTAX.SDK.csharp.ViewModels.Config;
using api.mstiTAX.SDK.csharp.ViewModels.Shared;
using Newtonsoft.Json;
using System;
using System.Net.Http;
using System.Threading.Tasks;

namespace api.mstiTAX.SDK.csharp.Services.Config
{
    public class ConfiguracoesAmbienteServices : GenericServices, IConfiguracoesAmbienteServices
    {
        private ConfigAmbienteSDK configAmbienteSDK;

        public ConfiguracoesAmbienteServices(ConfigAmbienteSDK configAmbienteSDK) : base(configAmbienteSDK)
        {
            this.configAmbienteSDK = configAmbienteSDK;
        }

        /// <summary>
        /// Obtem as configurações do ambiente da empresa, configurado na API.TAX
        /// </summary>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public async Task<TaxResultVM<ConfiguracoesTaxVM>> ObtemConfiguracoes()
        {
            string url = $"{configAmbienteSDK.URL}/tax/api/config";
            TaxResultVM<ConfiguracoesTaxVM> retorno = new TaxResultVM<ConfiguracoesTaxVM>();

            try
            {
                HttpResponseMessage response = await ExecutaGet(url);

                var resposta = JsonConvert.DeserializeObject<TaxResultVM<ConfiguracoesTaxVM>>(await response.Content.ReadAsStringAsync());

                if (resposta == null)
                {
                    retorno
                        .WithStatusCode(Enums.TaxEHttpStatusCode.BadRequest)
                        .WithMessage("Não foi possível obter a configuração do ambiente.");
                }
                else
                {
                    retorno = resposta;
                }

                return retorno;

            }
            catch (Exception ex)
            {
                string DetalheErro = "";
                DetalheErro += "Erro ao obter as configurações do ambiente na API.TAX." + " - " + ex.TaxGetAllInnerExceptionMessages() + "\n";
                DetalheErro += "Url: " + url + "\n";

                throw new Exception(DetalheErro);
            }
        }

        /// <summary>
        /// Configura o ambiente da empresa, na API.TAX
        /// </summary>
        /// <param name="configuracoes"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public async Task<TaxResultVM<ConfiguracoesTaxVM>> AtualizaConfiguracoes(ConfiguracoesTaxVM configuracoes)
        {
            string url = $"{configAmbienteSDK.URL}/tax/api/config";
            TaxResultVM<ConfiguracoesTaxVM> retorno = new TaxResultVM<ConfiguracoesTaxVM>();

            try
            {
                HttpResponseMessage response = await ExecutaPut(configuracoes, url);

                var resposta = JsonConvert.DeserializeObject<TaxResultVM<ConfiguracoesTaxVM>>(await response.Content.ReadAsStringAsync());

                if (resposta == null)
                {
                    retorno
                        .WithStatusCode(Enums.TaxEHttpStatusCode.BadRequest)
                        .WithMessage("Erro ao atualizar a configuração do ambiente da API.TAX.");
                }
                else
                {
                    retorno = resposta;
                }

                return retorno;

            }
            catch (Exception ex)
            {
                string DetalheErro = "";
                DetalheErro += "Erro ao obter as configurações." + " - " + ex.TaxGetAllInnerExceptionMessages() + "\n";
                DetalheErro += "Url: " + url + "\n";

                throw new Exception(DetalheErro);
            }
        }
    }
}
