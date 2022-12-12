using api.mstiTAX.SDK.csharp.Enums;
using api.mstiTAX.SDK.csharp.Extensions;
using api.mstiTAX.SDK.csharp.Helpers;
using api.mstiTAX.SDK.csharp.Services.Config;
using api.mstiTAX.SDK.csharp.Services.Shared.ViewModels.Input;
using api.mstiTAX.SDK.csharp.Services.Shared.ViewModels.Output;
using api.mstiTAX.SDK.csharp.ViewModels;
using api.mstiTAX.SDKcsharp.ViewModels;
using AutoMapper;
using MessagePack;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace api.mstiTAX.SDK.csharp.Services.NFCe
{
    public class NFCeRegrasFiscaisServices: GenericServices
    {
        private readonly IMapper _mapper;

        public NFCeRegrasFiscaisServices(IMapper mapper)
        {
            _mapper = MapeamentoProfile.GetMapper();
        }

        public async Task<ResultVM<RegraFiscalVM>> Incluir(RegraFiscalVM regra)
        {
            RegraFiscalMP regraPack = _mapper.Map<RegraFiscalVM, RegraFiscalMP>(regra);

            string url = ConfigAmbienteSDKServices.configAmbienteSDK.URL + "/api/mp/nfce/regrasfiscais";

            ResultVMPack<RegraFiscalMP> resultPack = new();
            ResultVM<RegraFiscalVM> result = new();

            try
            {
                HttpResponseMessage response = await ExecutaPost(regraPack, url);

                var resposta = await response.Content.ReadAsStreamAsync();

                if (resposta == null)
                {
                    resultPack
                        .WithStatusCode(EHttpStatusCode.BadRequest)
                        .WithMessage("Erro ao incluir Regra Fiscal para a NFC-e.");
                }
                else
                {
                    resultPack = MessagePackSerializer.Deserialize<ResultVMPack<RegraFiscalMP>>(resposta);
                }

                RegraFiscalVM formulaResposta = new();

                if (resultPack != null)
                {
                    formulaResposta = _mapper.Map<RegraFiscalMP, RegraFiscalVM>(resultPack.Data.FirstOrDefault());
                }

                return result.WithStatusCode(resultPack.HttpStatusCode)
                    .WithMessages(resultPack.Messages)
                    .WithData(formulaResposta);
            }
            catch (Exception ex)
            {
                string DetalheErro = "";
                DetalheErro += "Erro ao cadastrar uma nova Regra Fiscal para a NFC-e." + " - " + ex.GetAllInnerExceptionMessage() + "\n";
                DetalheErro += "Url: " + url + "\n";

                throw new Exception(DetalheErro);
            }
        }

        public async Task<ResultVM<RegraFiscalVM>> Duplicar(string id)
        {
            string url = ConfigAmbienteSDKServices.configAmbienteSDK.URL + "/api/mp/nfce/regrasfiscais/" + id + "/duplicar";

            ResultVMPack<RegraFiscalMP> resultPack = new();
            ResultVM<RegraFiscalVM> result = new();

            try
            {
                HttpResponseMessage response = await ExecutaPost("", url);

                var resposta = await response.Content.ReadAsStreamAsync();

                if (resposta == null)
                {
                    resultPack
                        .WithStatusCode(EHttpStatusCode.BadRequest)
                        .WithMessage("Erro ao duplicar Regra Fiscal para a NFC-e.");
                }
                else
                {
                    resultPack = MessagePackSerializer.Deserialize<ResultVMPack<RegraFiscalMP>>(resposta);
                }

                RegraFiscalVM formulaResposta = new();

                if (resultPack != null)
                {
                    formulaResposta = _mapper.Map<RegraFiscalMP, RegraFiscalVM>(resultPack.Data.FirstOrDefault());
                }

                return result.WithStatusCode(resultPack.HttpStatusCode)
                    .WithMessages(resultPack.Messages)
                    .WithData(formulaResposta);
            }
            catch (Exception ex)
            {
                string DetalheErro = "";
                DetalheErro += "Erro ao duplicar uma Regra Fiscal para a NFC-e." + " - " + ex.GetAllInnerExceptionMessage() + "\n";
                DetalheErro += "Url: " + url + "\n";

                throw new Exception(DetalheErro);
            }
        }

        public async Task<ResultVM<RegraFiscalVM>> Atualizar(RegraFiscalVM regra)
        {
            RegraFiscalMP regraPack = _mapper.Map<RegraFiscalVM, RegraFiscalMP>(regra);

            string url = ConfigAmbienteSDKServices.configAmbienteSDK.URL + "/api/mp/nfce/regrasfiscais";

            ResultVMPack<RegraFiscalMP> resultPack = new();
            ResultVM<RegraFiscalVM> result = new();

            try
            {
                HttpResponseMessage response = await ExecutaPut(regraPack, url);

                var resposta = await response.Content.ReadAsStreamAsync();

                if (resposta == null)
                {
                    resultPack
                        .WithStatusCode(EHttpStatusCode.BadRequest)
                        .WithMessage("Erro ao atualizar Regra Fiscal para a NFC-e.");
                }
                else
                {
                    resultPack = MessagePackSerializer.Deserialize<ResultVMPack<RegraFiscalMP>>(resposta);
                }

                RegraFiscalVM formulaResposta = new();

                if (resultPack != null)
                {
                    formulaResposta = _mapper.Map<RegraFiscalMP, RegraFiscalVM>(resultPack.Data.FirstOrDefault());
                }

                return result.WithStatusCode(resultPack.HttpStatusCode)
                    .WithMessages(resultPack.Messages)
                    .WithData(formulaResposta);
            }
            catch (Exception ex)
            {
                string DetalheErro = "";
                DetalheErro += "Erro ao atualizar uma Regra Fiscal para a NFC-e." + " - " + ex.GetAllInnerExceptionMessage() + "\n";
                DetalheErro += "Url: " + url + "\n";

                throw new Exception(DetalheErro);
            }
        }

        public async Task<ResultVM<string>> Delete(string id)
        {
            string url = ConfigAmbienteSDKServices.configAmbienteSDK.URL + "/api/mp/nfce/regrasfiscais/" + id;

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
                        .WithMessage("Erro ao deletar Regra Fiscal para a NFC-e.");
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
                DetalheErro += "Erro ao deletar uma Regra Fiscal para a NFC-e." + " - " + ex.GetAllInnerExceptionMessage() + "\n";
                DetalheErro += "Url: " + url + "\n";

                throw new Exception(DetalheErro);
            }
        }

        public async Task<ResultVM<RegraFiscalVM>> GetById(string id)
        {
            string url = ConfigAmbienteSDKServices.configAmbienteSDK.URL + "/api/mp/nfce/regrasfiscais/" + id;

            ResultVMPack<RegraFiscalMP> resultPack = new();
            ResultVM<RegraFiscalVM> result = new();

            try
            {
                HttpResponseMessage response = await ExecutaGet(url);

                var resposta = await response.Content.ReadAsStreamAsync();

                if (resposta == null)
                {
                    resultPack
                        .WithStatusCode(EHttpStatusCode.BadRequest)
                        .WithMessage("Não foi possível obter a Regra Fiscal pelo id.");
                }
                else
                {
                    resultPack = MessagePackSerializer.Deserialize<ResultVMPack<RegraFiscalMP>>(resposta);
                }

                RegraFiscalVM formulaResposta = new();

                if (resultPack != null)
                {
                    formulaResposta = _mapper.Map<RegraFiscalMP, RegraFiscalVM>(resultPack.Data.FirstOrDefault());
                }

                return result.WithStatusCode(resultPack.HttpStatusCode)
                    .WithMessages(resultPack.Messages)
                    .WithData(formulaResposta);
            }
            catch (Exception ex)
            {
                string DetalheErro = "";
                DetalheErro += "Erro ao obter a Regra Fiscal pelo id." + " - " + ex.GetAllInnerExceptionMessage() + "\n";
                DetalheErro += "Url: " + url + "\n";

                throw new Exception(DetalheErro);
            }
        }

        public async Task<ResultVM<RegraFiscalVM>> GetAll(int limit = 100, int skip = 0, string filter = "")
        {
            string url = ConfigAmbienteSDKServices.configAmbienteSDK.URL + "/api/mp/nfce/regrasfiscais?$limit=" + limit + "&$skip=" + skip;

            if (filter != null)
            {
                url += "$filter=" + filter;
            }

            ResultVMPack<RegraFiscalMP> resultPack = new();
            ResultVM<RegraFiscalVM> result = new();

            try
            {
                HttpResponseMessage response = await ExecutaGet(url);

                var resposta = await response.Content.ReadAsStreamAsync();

                if (resposta == null)
                {
                    resultPack
                        .WithStatusCode(EHttpStatusCode.BadRequest)
                        .WithMessage("Erro ao buscar as Regras Fiscais da NFC-e.");
                }
                else
                {
                    resultPack = MessagePackSerializer.Deserialize<ResultVMPack<RegraFiscalMP>>(resposta);
                }

                List<RegraFiscalVM> formulasResposta = new();

                if (resultPack != null)
                {
                    for (int i = 0; i < resultPack.Data.Count; i++)
                    {
                        RegraFiscalVM formulaResposta = _mapper.Map<RegraFiscalMP, RegraFiscalVM>(resultPack.Data[i]);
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
                DetalheErro += "Erro ao buscar as Regras Fiscais da NFC-e." + " - " + ex.GetAllInnerExceptionMessage() + "\n";
                DetalheErro += "Url: " + url + "\n";

                throw new Exception(DetalheErro);
            }
        }

        public async Task<ResultVM<string>> IncluirRegrasPadroes()
        {
            string url = ConfigAmbienteSDKServices.configAmbienteSDK.URL + "api/mp/nfce/regrasfiscais/padroes/cargainicial";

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

        public async Task<ResultVM<string>> ExcluirRegrasPadroes()
        {
            string url = ConfigAmbienteSDKServices.configAmbienteSDK.URL + "api/mp/nfce/regrasfiscais/padroes/excluirtodas";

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
