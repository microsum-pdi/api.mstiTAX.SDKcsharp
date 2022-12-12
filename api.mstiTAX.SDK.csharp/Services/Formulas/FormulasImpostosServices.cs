using api.mstiTAX.SDK.csharp.Enums;
using api.mstiTAX.SDK.csharp.Extensions;
using api.mstiTAX.SDK.csharp.Services.Config;
using api.mstiTAX.SDK.csharp.Services.Formulas.ViewModels.Input;
using api.mstiTAX.SDK.csharp.ViewModels;
using MessagePack;
using AutoMapper;
using api.mstiTAX.SDK.csharp.Helpers;
using api.mstiTAX.SDKcsharp.ViewModels;

namespace api.mstiTAX.SDK.csharp.Services.Formulas
{
    public class FormulasImpostosServices : GenericServices
    {

        private readonly IMapper _mapper;

        public FormulasImpostosServices(IMapper mapper)
        {
            _mapper = MapeamentoProfile.GetMapper();
        }

        public async Task<ResultVM<FormulaImpostoVM>> Incluir(FormulaImpostoVM formula)
        {
            FormulaImpostoMP formulaMP = _mapper.Map<FormulaImpostoVM, FormulaImpostoMP>(formula);

            string url = ConfigAmbienteSDKServices.configAmbienteSDK.URL + "/api/mp/formulas";

            ResultVMPack<FormulaImpostoMP> resultPack = new();
            ResultVM<FormulaImpostoVM> result = new();

            try
            {
                HttpResponseMessage response = await ExecutaPost(formulaMP, url);

                var resposta = await response.Content.ReadAsStreamAsync();

                if (resposta == null)
                {
                    resultPack
                        .WithStatusCode(EHttpStatusCode.BadRequest)
                        .WithMessage("Erro ao incluir Fórmula.");
                }
                else
                {
                    resultPack = MessagePackSerializer.Deserialize<ResultVMPack<FormulaImpostoMP>>(resposta);
                }

                FormulaImpostoVM formulaResposta = new();

                if (resultPack != null)
                {
                    formulaResposta = _mapper.Map<FormulaImpostoMP, FormulaImpostoVM>(resultPack.Data.FirstOrDefault());
                }

                return result.WithStatusCode(resultPack.HttpStatusCode)
                    .WithMessages(resultPack.Messages)
                    .WithData(formulaResposta);
            }
            catch (Exception ex)
            {
                string DetalheErro = "";
                DetalheErro += "Erro ao incluir Fórmula." + " - " + ex.GetAllInnerExceptionMessage() + "\n";
                DetalheErro += "Url: " + url + "\n";

                throw new Exception(DetalheErro);
            }
        }

        public async Task<ResultVM<FormulaImpostoVM>> Duplicar(string id)
        {
            string url = ConfigAmbienteSDKServices.configAmbienteSDK.URL + "/api/mp/formulas/" + id + "/duplicar";

            ResultVMPack<FormulaImpostoMP> resultPack = new();
            ResultVM<FormulaImpostoVM> result = new();

            try
            {
                HttpResponseMessage response = await ExecutaPost("", url);

                var resposta = await response.Content.ReadAsStreamAsync();

                if (resposta == null)
                {
                    resultPack
                        .WithStatusCode(EHttpStatusCode.BadRequest)
                        .WithMessage("Erro ao duplicar Fórmula.");
                }
                else
                {
                    resultPack = MessagePackSerializer.Deserialize<ResultVMPack<FormulaImpostoMP>>(resposta);
                }

                FormulaImpostoVM formulaResposta = new();

                if (resultPack != null)
                {
                    formulaResposta = _mapper.Map<FormulaImpostoMP, FormulaImpostoVM>(resultPack.Data.FirstOrDefault());
                }

                return result.WithStatusCode(resultPack.HttpStatusCode)
                    .WithMessages(resultPack.Messages)
                    .WithData(formulaResposta);
            }
            catch (Exception ex)
            {
                string DetalheErro = "";
                DetalheErro += "Erro ao duplicar Fórmula." + " - " + ex.GetAllInnerExceptionMessage() + "\n";
                DetalheErro += "Url: " + url + "\n";

                throw new Exception(DetalheErro);
            }
        }

        public async Task<ResultVM<FormulaImpostoVM>> Atualizar(FormulaImpostoVM formula)
        {
            FormulaImpostoMP formulaMP = _mapper.Map<FormulaImpostoVM, FormulaImpostoMP>(formula);

            string url = ConfigAmbienteSDKServices.configAmbienteSDK.URL + "/api/mp/formulas";

            ResultVMPack<FormulaImpostoMP> resultPack = new();
            ResultVM<FormulaImpostoVM> result = new();

            try
            {
                HttpResponseMessage response = await ExecutaPut(formulaMP, url);

                var resposta = await response.Content.ReadAsStreamAsync();

                if (resposta == null)
                {
                    resultPack
                        .WithStatusCode(EHttpStatusCode.BadRequest)
                        .WithMessage("Erro ao atualizar Fórmula.");
                }
                else
                {
                    resultPack = MessagePackSerializer.Deserialize<ResultVMPack<FormulaImpostoMP>>(resposta);
                }

                FormulaImpostoVM formulaResposta = new();

                if (resultPack != null)
                {
                    formulaResposta = _mapper.Map<FormulaImpostoMP, FormulaImpostoVM>(resultPack.Data.FirstOrDefault());
                }

                return result.WithStatusCode(resultPack.HttpStatusCode)
                    .WithMessages(resultPack.Messages)
                    .WithData(formulaResposta);
            }
            catch (Exception ex)
            {
                string DetalheErro = "";
                DetalheErro += "Erro ao atualizar Fórmula." + " - " + ex.GetAllInnerExceptionMessage() + "\n";
                DetalheErro += "Url: " + url + "\n";

                throw new Exception(DetalheErro);
            }

        }

        public async Task<ResultVM<string>> Delete(string id)
        {
            string url = ConfigAmbienteSDKServices.configAmbienteSDK.URL + "/api/mp/formulas/" + id;

            ResultVMPack<string> resultPack = new();
            ResultVM<string> result = new();

            try
            {
                HttpResponseMessage response = await ExecutaDelete(url);

                var resposta = await response.Content.ReadAsStreamAsync();

                if (resposta == null)
                {
                    result
                        .WithStatusCode(EHttpStatusCode.BadRequest)
                        .WithMessage("Erro ao excluir Fórmula.");
                }
                else
                {
                    resultPack = MessagePackSerializer.Deserialize<ResultVMPack<string>>(resposta);
                }

                return result.WithStatusCode(resultPack.HttpStatusCode)
                    .WithMessages(resultPack.Messages)
                    .WithDatas(resultPack.Data);
            }
            catch (Exception ex)
            {
                string DetalheErro = "";
                DetalheErro += "Erro ao excluir Fórmula." + " - " + ex.GetAllInnerExceptionMessage() + "\n";
                DetalheErro += "Url: " + url + "\n";

                throw new Exception(DetalheErro);
            }
        }

        public async Task<ResultVM<FormulaImpostoVM>> GetById(string id)
        {
            string url = ConfigAmbienteSDKServices.configAmbienteSDK.URL + "/api/mp/formulas/" + id;

            ResultVMPack<FormulaImpostoMP> resultPack = new();
            ResultVM<FormulaImpostoVM> result = new();

            try
            {
                HttpResponseMessage response = await ExecutaGet(url);

                var resposta = await response.Content.ReadAsStreamAsync();

                if (resposta == null)
                {
                    resultPack
                        .WithStatusCode(EHttpStatusCode.BadRequest)
                        .WithMessage("Não foi possível obter a Fórmula pelo id.");
                }
                else
                {
                    resultPack = MessagePackSerializer.Deserialize<ResultVMPack<FormulaImpostoMP>>(resposta);
                }

                FormulaImpostoVM formulaResposta = new();

                if (resultPack != null)
                {
                    formulaResposta = _mapper.Map<FormulaImpostoMP, FormulaImpostoVM>(resultPack.Data.FirstOrDefault());
                }

                return result.WithStatusCode(resultPack.HttpStatusCode)
                    .WithMessages(resultPack.Messages)
                    .WithData(formulaResposta);
            }
            catch (Exception ex)
            {
                string DetalheErro = "";
                DetalheErro += "Erro ao obter a Fórmula pelo id." + " - " + ex.GetAllInnerExceptionMessage() + "\n";
                DetalheErro += "Url: " + url + "\n";

                throw new Exception(DetalheErro);
            }
        }

        public async Task<ResultVM<FormulaImpostoVM>> GetAll(int limit = 100, int skip = 0, string filter = "")
        {

            string url = ConfigAmbienteSDKServices.configAmbienteSDK.URL + "/api/mp/formulas?$limit=" + limit + "&$skip=" + skip;

            if (filter != null)
            {
                url += "$filter=" + filter;
            }

            ResultVMPack<FormulaImpostoMP> resultPack = new();
            ResultVM<FormulaImpostoVM> result = new();

            try
            {
                HttpResponseMessage response = await ExecutaGet(url);

                var resposta = await response.Content.ReadAsStreamAsync();

                if (resposta == null)
                {
                    resultPack
                        .WithStatusCode(EHttpStatusCode.BadRequest)
                        .WithMessage("Erro ao buscar as fórmulas.");
                }
                else
                {
                    resultPack = MessagePackSerializer.Deserialize<ResultVMPack<FormulaImpostoMP>>(resposta);
                }

                List<FormulaImpostoVM> formulasResposta = new();

                if (resultPack != null)
                {
                    for(int i = 0; i < resultPack.Data.Count; i++)
                    {
                        FormulaImpostoVM formulaResposta = _mapper.Map<FormulaImpostoMP, FormulaImpostoVM>(resultPack.Data[i]);
                        formulasResposta.Add(formulaResposta);
                    }
                }

                return result.WithStatusCode(resultPack.HttpStatusCode)
                    .WithMessages(resultPack.Messages)
                    .WithDatas(formulasResposta);

            }
            catch (Exception ex)
            {
                string DetalheErro = "";
                DetalheErro += "Erro ao buscar as fórmulas." + " - " + ex.GetAllInnerExceptionMessage() + "\n";
                DetalheErro += "Url: " + url + "\n";

                throw new Exception(DetalheErro);
            }
        }

        public async Task<ResultVM<string>> IncluirFormulasPadroes()
        {
            string url = ConfigAmbienteSDKServices.configAmbienteSDK.URL + "/api/mp/formulas/padroes/cargainicial";

            ResultVMPack<string> resultPack = new();
            ResultVM<string> result = new();

            try
            {
                HttpResponseMessage response = await ExecutaPut("", url);

                var resposta = await response.Content.ReadAsStreamAsync();

                if (resposta == null)
                {
                    resultPack
                        .WithStatusCode(EHttpStatusCode.BadRequest)
                        .WithMessage("Erro ao incluir regras padrões");
                }
                else
                {
                    resultPack = MessagePackSerializer.Deserialize<ResultVMPack<string>>(resposta);
                }

                return result.WithStatusCode(resultPack.HttpStatusCode)
                    .WithMessages(resultPack.Messages)
                    .WithDatas(resultPack.Data);
            }
            catch (Exception ex)
            {
                string DetalheErro = "";
                DetalheErro += "Erro ao incluir regras padrões." + " - " + ex.GetAllInnerExceptionMessage() + "\n";
                DetalheErro += "Url: " + url + "\n";

                throw new Exception(DetalheErro);
            }
        }

        public async Task<ResultVM<string>> ExcluirFormulasPadroes()
        {
            string url = ConfigAmbienteSDKServices.configAmbienteSDK.URL + "/api/mp/formulas/padroes/excluirtodas";

            ResultVMPack<string> resultPack = new();
            ResultVM<string> result = new();

            try
            {
                HttpResponseMessage response = await ExecutaDelete(url);

                var resposta = await response.Content.ReadAsStreamAsync();

                if (resposta == null)
                {
                    resultPack
                        .WithStatusCode(EHttpStatusCode.BadRequest)
                        .WithMessage("Erro ao excluir regras padrões");
                }
                else
                {
                    resultPack = MessagePackSerializer.Deserialize<ResultVMPack<string>>(resposta);
                }

                return result.WithStatusCode(resultPack.HttpStatusCode)
                             .WithMessages(resultPack.Messages)
                             .WithDatas(resultPack.Data);
            }
            catch (Exception ex)
            {
                string DetalheErro = "";
                DetalheErro += "Erro ao excluir regras padrões." + " - " + ex.GetAllInnerExceptionMessage() + "\n";
                DetalheErro += "Url: " + url + "\n";

                throw new Exception(DetalheErro);
            }
        }
    }
}
