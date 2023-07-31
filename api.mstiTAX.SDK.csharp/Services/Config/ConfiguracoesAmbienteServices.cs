using api.mstiTAX.SDK.csharp.Extensions;
using api.mstiTAX.SDK.csharp.Interfaces;
using api.mstiTAX.SDK.csharp.ViewModels;
using api.mstiTAX.SDK.csharp.ViewModels.Config;
using api.mstiTAX.SDK.csharp.ViewModels.Shared;
using Newtonsoft.Json;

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
        public async Task<TaxResultVM<ConfiguracoesTAXVM>> ObtemConfiguracoes()
        {
            string url = $"{configAmbienteSDK.URL}/api/config";
            TaxResultVM<ConfiguracoesTAXVM> retorno = new();

            try
            {
                HttpResponseMessage response = await ExecutaGet(url);

                var resposta = JsonConvert.DeserializeObject<TaxResultVM<ConfiguracoesTAXVM>>(await response.Content.ReadAsStringAsync());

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
                DetalheErro += "Erro ao obter as configurações do ambiente na API.TAX." + " - " + ex.GetAllInnerExceptionsMessage() + "\n";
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
        public async Task<TaxResultVM<ConfiguracoesTAXVM>> AtualizaConfiguracoes(ConfiguracoesTAXVM configuracoes)
        {
            string url = $"{configAmbienteSDK.URL}/api/config";
            TaxResultVM<ConfiguracoesTAXVM> retorno = new();

            try
            {
                HttpResponseMessage response = await ExecutaPut(configuracoes, url);

                var resposta = JsonConvert.DeserializeObject<TaxResultVM<ConfiguracoesTAXVM>>(await response.Content.ReadAsStringAsync());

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
                DetalheErro += "Erro ao obter as configurações." + " - " + ex.GetAllInnerExceptionsMessage() + "\n";
                DetalheErro += "Url: " + url + "\n";

                throw new Exception(DetalheErro);
            }
        }
    }
}
