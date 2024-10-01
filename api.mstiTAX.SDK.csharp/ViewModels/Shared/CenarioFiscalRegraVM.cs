using api.mstiTAX.SDK.csharp.Extensions;
using api.mstiTAX.SDK.csharp.Resources;
using System.Collections.Generic;

namespace api.mstiTAX.SDK.csharp.ViewModels.Shared
{
    /// <summary>
    /// Cenário fiscal armazenado dentro das regras tributárias
    /// A validação aqui é mais simples, pois podem ser armazenadas regras genéricas 
    /// onde a maioria dos atributos podem ser nulos
    /// </summary>
    public class CenarioFiscalRegraVM : CenarioFiscalBaseVM
    {
        public CenarioFiscalRegraVM(
            EntidadeComercialVM Emitente, 
            EntidadeComercialVM Destinatario,
            int? FinNFe,
            int? Destinacao, 
            int? LocalDestinacao,
            int? Operacao,
            string OperacaoInternacional,
            string NaturezaDaOperacao, 
            List<CampoAdicionalVM> CamposAdicionais
            ) : base(Emitente, Destinatario, FinNFe,Destinacao, LocalDestinacao,
            Operacao, OperacaoInternacional, NaturezaDaOperacao, CamposAdicionais)
        {
            this.Emitente = Emitente;
            this.Destinatario = Destinatario;
            this.FinNFe = FinNFe;
            this.Destinacao = Destinacao;
            this.LocalDestinacao = LocalDestinacao;
            this.Operacao = Operacao;
            this.CamposAdicionais = CamposAdicionais;

            //Adiciona os campos adicionais da operação comercial na lista de itens validáveis
            for (int i = 0; i < CamposAdicionais?.Count; i++)
            {
                AddNotifications(CamposAdicionais[i]);
            }

            ExecutaValidacoes();
        }

        private void ExecutaValidacoes()
        {
            if (FinNFe != null && !FinNFe.ToString().ContainedInList(false, "1", "2", "3", "4"))
            {
                AddNotification("CenarioFiscal.FinNFe ('" + FinNFe + "')", TaxResources.CenarioFiscalFinalidadeIncorreta);
            }

            if (Destinacao != null && !Destinacao.ToString().ContainedInList(false, "1", "2"))
            {
                AddNotification("CenarioFiscal.Destinacao ('" + Destinacao + "')", TaxResources.CenarioFiscalDestinacaoIncorreta);
            }

            if (LocalDestinacao != null && !LocalDestinacao.ToString().ContainedInList(false, "1", "2", "3"))
            {
                AddNotification("CenarioFiscal.LocalDestinacao ('" + LocalDestinacao + "')", TaxResources.CenarioFiscalLocalDestinacaoIncorreta);
            }

            if (Operacao != null && !Operacao.ToString().ContainedInList(false, "0", "1"))
            {
                AddNotification("CenarioFiscal.Operacao ('" + Operacao + "')", TaxResources.CenarioFiscalOperacaoIncorreta);
            }

            //Emitente
            if (Emitente != null)
            {
                if (Emitente.UF != null && Emitente.UF == null)
                {
                    AddNotification("CenarioFiscal.Emitente.UF ('" + Emitente.UF + "')", TaxResources.RemetenteUFPreenchidoIncorretamente);
                }

                if (Emitente.ContribuinteICMS != null && Emitente.ContribuinteICMS == null)
                {
                    AddNotification("CenarioFiscal.Emitente.ContribuinteICMS ('" + Emitente.ContribuinteICMS + "')", TaxResources.RemetenteContribuintePreenchidoIncorretamente);
                }

                if (Emitente.RegimeTributario != null && !Emitente.RegimeTributario.ToString().ContainedInList(false, "1", "2", "3"))
                {
                    AddNotification("CenarioFiscal.Emitente.RegimeTributario ('" + Emitente.RegimeTributario + "')", TaxResources.RemetenteRegimeTributarioPreenchidoIncorretamente);
                }

                if (Emitente.IndIEDest != null && !Emitente.IndIEDest.ToString().ContainedInList(false, "1", "2", "9"))
                {
                    AddNotification("CenarioFiscal.Emitente.IndIEDest ('" + Emitente.IndIEDest + "')", TaxResources.RemetenteIndicadorDaIeIncorreto);
                }

                //Adiciona os campos adicionais do emitente na lista de itens validáveis
                for (int i = 0; i < Emitente.CamposAdicionais?.Count; i++)
                {
                    AddNotifications(Emitente.CamposAdicionais[i]);
                }
            }

            //Destinatário
            if (Destinatario != null)
            {
                if (Destinatario.UF != null && Destinatario.UF == null)
                {
                    AddNotification("Destinatário.UF ('" + Destinatario.UF + "')", TaxResources.DestinatarioUFPreenchidoIncorretamente);
                }

                if (Destinatario.ContribuinteICMS != null && Destinatario.ContribuinteICMS == null)
                {
                    AddNotification("Destinatário.ContribuinteICMS ('" + Destinatario.ContribuinteICMS + "')", TaxResources.DestinatarioContribuintePreenchidoIncorretamente);
                }

                if (Destinatario.RegimeTributario != null && !Destinatario.RegimeTributario.ToString().ContainedInList(false, "1", "2", "3"))
                {
                    AddNotification("Destinatário.RegimeTributario (" + Destinatario.RegimeTributario + ")", TaxResources.DestinatarioRegimeTributarioPreenchidoIncorretamente);
                }

                if (Destinatario.IndIEDest != null && !Destinatario.IndIEDest.ToString().ContainedInList(false, "1", "2", "3"))
                {
                    AddNotification("Destinatário.IndIEDest ('" + Destinatario.IndIEDest + "')", TaxResources.DestinatarioIndicadorDaIeIncorreto);
                }

                //Adiciona os campos adicionais do destinatário na lista de itens validáveis
                for (int i = 0; i < Destinatario.CamposAdicionais?.Count; i++)
                {
                    AddNotifications(Destinatario.CamposAdicionais[i]);
                }
            }
        }

        /// <summary>
        /// Verifica se pelo menos um campo do objeto (this) está preenchido
        /// </summary>
        /// <returns></returns>
        public bool AlgumCampoPreenchido()
        {
            if (FinNFe != null) return true;
            if (Destinacao != null) return true;
            if (LocalDestinacao != null) return true;
            if (Operacao != null) return true;
            if (!string.IsNullOrEmpty(OperacaoInternacional)) return true;
            if (!string.IsNullOrEmpty(NaturezaDaOperacao)) return true;
            if (Emitente != null && Emitente.AlgumCampoPreenchido()) return true;
            if (Destinatario != null && Destinatario.AlgumCampoPreenchido()) return true;

            return false;
        }
    }
}