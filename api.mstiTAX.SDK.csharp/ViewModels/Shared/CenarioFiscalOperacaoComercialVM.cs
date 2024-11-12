using api.mstiTAX.SDK.csharp.Extensions;
using api.mstiTAX.SDK.csharp.Resources;
using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace api.mstiTAX.SDK.csharp.ViewModels.Shared
{
    [ComVisible(true)]
    [ClassInterface(ClassInterfaceType.AutoDual)]
    [AutoGuid]
    public class CenarioFiscalOperacaoComercialVM : CenarioFiscalBaseVM
    {
        public CenarioFiscalOperacaoComercialVM(
            EntidadeComercialVM Emitente, EntidadeComercialVM Destinatario, int? FinNFe,
            int? Destinacao, int? LocalDestinacao,
            int? Operacao, string OperacaoInternacional, string NaturezaDaOperacao, 
            CampoAdicionalVM[] CamposAdicionais
            ) : base(Emitente, Destinatario, FinNFe, Destinacao, LocalDestinacao,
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
            for (int i = 0; i < CamposAdicionais?.Length; i++)
            {
                AddNotifications(CamposAdicionais[i]);
            }

            ExecutaValidacoes();
        }

        private void ExecutaValidacoes()
        {
            if (!FinNFe.ToString().ContainedInList(false, "1", "2", "3", "4"))
            {
                AddNotification("CenarioFiscal.FinNFe (" + FinNFe + ")", TaxResources.CenarioFiscalFinalidadeIncorreta);
            }

            if (!Destinacao.ToString().ContainedInList(false, "1", "2"))
            {
                AddNotification("CenarioFiscal.Destinacao (" + Destinacao + ")", TaxResources.CenarioFiscalDestinacaoIncorreta);
            }

            if (!LocalDestinacao.ToString().ContainedInList(false, "1", "2", "3"))
            {
                AddNotification("CenarioFiscal.LocalDestinacao (" + LocalDestinacao + ")", TaxResources.CenarioFiscalLocalDestinacaoIncorreta);
            }

            if (!Operacao.ToString().ContainedInList(false, "0", "1"))
            {
                AddNotification("CenarioFiscal.Operacao (" + Operacao + ")", TaxResources.CenarioFiscalOperacaoIncorreta);
            }

            if (string.IsNullOrEmpty(OperacaoInternacional))
            {
                AddNotification("CenarioFiscal.OperacaoInternacional (" + OperacaoInternacional + ")", TaxResources.CenarioFiscalOperacaoInternacional);
            }
            else if (!OperacaoInternacional.ToString().ContainedInList(false, "Sim", "Não"))
            {
                AddNotification("CenarioFiscal.OperacaoInternacional (" + OperacaoInternacional + ")", TaxResources.CenarioFiscalOperacaoInternacional);
            }

            //Emitente
            if (Emitente.UF == null)
            {
                AddNotification("CenarioFiscal.Emitente.UF (" + Emitente.UF + ")", TaxResources.RemetenteUFPreenchidoIncorretamente);
            }

            if (Emitente.ContribuinteICMS == null)
            {
                AddNotification("CenarioFiscal.Emitente.ContribuinteICMS (" + Emitente.ContribuinteICMS + ")", TaxResources.RemetenteContribuintePreenchidoIncorretamente);
            }

            if (!Emitente.RegimeTributario.ToString().ContainedInList(false, "1", "2", "3"))
            {
                AddNotification("CenarioFiscal.Emitente.RegimeTributario (" + Emitente.RegimeTributario + ")", TaxResources.RemetenteRegimeTributarioPreenchidoIncorretamente);
            }

            if (!Emitente.IndIEDest.ToString().ContainedInList(false, "1", "2", "9"))
            {
                AddNotification("CenarioFiscal.Emitente.IndIEDest (" + Emitente.IndIEDest + ")", TaxResources.RemetenteIndicadorDaIeIncorreto);
            }

            // Cumulatividade do regime de apuração
            if (Emitente.LucroRealCumulativo == "Sim" && Emitente.LucroRealNaoCumulativo == "Sim")
            {
                AddNotification("CenarioFiscal.Emitente.LucroReal...", TaxResources.RemetenteIndicadorCumulatividade);
            }

            // LucroRealCumulativo
            if (string.IsNullOrEmpty(Emitente.LucroRealCumulativo))
            {
                AddNotification("CenarioFiscal.Emitente.LucroRealCumulativo (" + Emitente.LucroRealCumulativo + ")", TaxResources.RemetenteLucroRealCumulativoIncorreto);
            }
            else if (!Emitente.LucroRealCumulativo.ToString().ContainedInList(false, "Sim", "Não"))
            {
                AddNotification("CenarioFiscal.Emitente.LucroRealCumulativo (" + Emitente.LucroRealCumulativo + ")", TaxResources.RemetenteLucroRealCumulativoIncorreto);
            }

            // LucroRealNaoCumulativo
            if (string.IsNullOrEmpty(Emitente.LucroRealNaoCumulativo))
            {
                AddNotification("CenarioFiscal.Emitente.LucroRealNaoCumulativo (" + Emitente.LucroRealNaoCumulativo + ")", TaxResources.RemetenteLucroRealNaoCumulativoIncorreto);
            }
            else if (!Emitente.LucroRealNaoCumulativo.ToString().ContainedInList(false, "Sim", "Não"))
            {
                AddNotification("CenarioFiscal.Emitente.LucroRealNaoCumulativo (" + Emitente.LucroRealNaoCumulativo + ")", TaxResources.RemetenteLucroRealNaoCumulativoIncorreto);
            }

            // IndustrialOuEquiparado
            if (string.IsNullOrEmpty(Emitente.IndustrialOuEquiparado))
            {
                AddNotification("CenarioFiscal.Emitente.IndustrialOuEquiparado (" + Emitente.IndustrialOuEquiparado + ")", TaxResources.RemetenteIndustrialOuEquiparadoIncorreto);
            }
            else if (!Emitente.IndustrialOuEquiparado.ToString().ContainedInList(false, "Sim", "Não"))
            {
                AddNotification("CenarioFiscal.Emitente.IndustrialOuEquiparado (" + Emitente.IndustrialOuEquiparado + ")", TaxResources.RemetenteIndustrialOuEquiparadoIncorreto);
            }

            //Adiciona os campos adicionais do emitente na lista de itens validáveis
            for (int i = 0; i < Emitente.CamposAdicionais?.Length; i++)
            {
                AddNotifications(Emitente.CamposAdicionais[i]);
            }

            //Destinatário
            if (Destinatario.UF == null)
            {
                AddNotification("Destinatário.UF (" + Destinatario.UF + ")", TaxResources.DestinatarioUFPreenchidoIncorretamente);
            }

            if (Destinatario.ContribuinteICMS == null)
            {
                AddNotification("Destinatário.ContribuinteICMS (" + Destinatario.ContribuinteICMS + ")", TaxResources.DestinatarioContribuintePreenchidoIncorretamente);
            }

            if (Destinatario?.ContribuinteICMS == "Sim")
            {
                if (!Destinatario.RegimeTributario.ToString().ContainedInList(false, "1", "2", "3"))
                {
                    AddNotification("Destinatário.RegimeTributario (" + Destinatario.RegimeTributario + ")", TaxResources.DestinatarioRegimeTributarioPreenchidoIncorretamente);
                }
            }

            if (!Destinatario.IndIEDest.ToString().ContainedInList(false, "1", "2", "9"))
            {
                AddNotification("Destinatário.IndIEDest (" + Destinatario.IndIEDest + ")", TaxResources.DestinatarioIndicadorDaIeIncorreto);
            }

            //Adiciona os campos adicionais do destinatário na lista de itens validáveis
            for (int i = 0; i < Destinatario.CamposAdicionais?.Length; i++)
            {
                AddNotifications(Destinatario.CamposAdicionais[i]);
            }
        }
    }
}