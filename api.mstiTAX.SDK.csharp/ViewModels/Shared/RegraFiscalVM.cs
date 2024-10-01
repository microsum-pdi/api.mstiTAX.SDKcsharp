using api.mstiTAX.SDK.csharp.Enums;
using api.mstiTAX.SDK.csharp.Resources;
using api.mstiTAX.SDK.csharp.ViewModels.Notifications;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;

namespace api.mstiTAX.SDK.csharp.ViewModels.Shared
{
    /// <summary> 
    /// Informações da Nota Fiscal Eletrônica 
    /// </summary> 
    public partial class RegraFiscalVM : TaxNotificavel
    {
        public RegraFiscalVM(string Padrao, TaxETipoRegra Tipo, string Ativa, string Descricao, string EmbasamentoLegal, 
            DateTime? VigenciaInicio, DateTime? VigenciaFim, string Condicao, CenarioFiscalRegraVM cenarioFiscal, 
            ItemFiscalRegraVM itemFiscal, ICollection<ManipuladorVM> Manipuladores, ICollection<string> EvitarRegras)
        {
            this.Padrao = Padrao;
            this.Tipo = Tipo;
            this.Ativa = Ativa;
            this.Descricao = Descricao;
            this.EmbasamentoLegal = EmbasamentoLegal;
            this.VigenciaInicio = VigenciaInicio;
            this.VigenciaFim = VigenciaFim;
            this.Condicao = Condicao;
            this.CenarioFiscal = cenarioFiscal;
            this.ItemFiscal = itemFiscal;
            this.Manipuladores = Manipuladores;
            this.EvitarRegras = EvitarRegras;

            //Adiciona o CenarioFiscal na lista de itens validaveis
            if (CenarioFiscal != null)
            {
                AddNotifications(CenarioFiscal);
            }

            //Adiciona o ItemFiscal na lista de itens validaveis
            if (ItemFiscal != null)
            {
                AddNotifications(ItemFiscal);
            }

            //Adiciona os manipuladores na lista de itens validaveis
            if (Manipuladores != null && Manipuladores?.Count > 0)
            {
                foreach (var manipulador in Manipuladores)
                {
                    AddNotifications(manipulador);
                }
            }

            ExecutaValidacoes();
        }

        private void ExecutaValidacoes()
        {
            if (Padrao == "Sim")
            {
                AddNotification("Padrao ('Sim')", TaxResources.ViolacaoRegraPadrao);
            }

            #region Cenário fiscal e item fiscal
            bool AlgumItemPreenchido = false;
            // Não preenchido o cenário fiscal, nem o item fiscal
            if (CenarioFiscal == null && ItemFiscal == null)
            {
                AddNotification("Regra muito genérica", TaxResources.RegraMuitoGenerica);
            }
            else
            {
                if (CenarioFiscal != null && CenarioFiscal.AlgumCampoPreenchido())
                {
                    AlgumItemPreenchido = true;
                }
                if (ItemFiscal != null && ItemFiscal.AlgumCampoPreenchido())
                {
                    AlgumItemPreenchido = true;
                }

                if (!AlgumItemPreenchido)
                {
                    AddNotification("Regra muito genérica", TaxResources.RegraMuitoGenerica);
                }
            }
            #endregion

            if (string.IsNullOrEmpty(Descricao))
            {
                AddNotification("Descricao ('" + Descricao + "')", TaxResources.DescricaoDaRegraNaoPreenchida);
            }
            else
            {
                if (Descricao.StartsWith("MSTI-"))
                    AddNotification("Descricao ('" + Descricao + "')", TaxResources.RegraViolacaoDeDescricaoReservadaMSTI);
                if (Descricao.Contains("█")) // <- ALT + 987
                    AddNotification("Descricao ('" + Descricao + "')", TaxResources.RegraViolacaoDeDescricaoCaractereSeparador);
            }

            if (Manipuladores == null || Manipuladores?.Count == 0)
            {
                AddNotification("Manipuladores", TaxResources.ManipuladoresDaRegraNaoPreenchidos);
            }
        }

        public void RemoveCaracteresIlegais()
        {
            Descricao = Descricao.Replace(";", ",");
            EmbasamentoLegal = EmbasamentoLegal?.Replace(";", ",");
            foreach (var item in Manipuladores.ToList())
            {
                item.Valor = item.Valor.Replace(";", ",");
            }
        }

        /// <summary>
        /// Identificador único da regra no banco de dados
        /// </summary>
        [JsonProperty(Order = 1)]
        public string Id { get; set; }

        /// <summary>
        /// Indica que esta é uma regra padrão, definida pela Microsum, portanto, não pode ser editada pelo usuário comum
        /// <para>Sim/Não</para> 
        /// </summary>
        [JsonProperty(Order = 2)]
        public string Padrao { get; set; }

        [JsonProperty(Order = 3)]
        public TaxETipoRegra Tipo { get; set; }

        /// <summary>
        /// Indica se a regra está ativa ou inativa
        /// Regras padrões, definidas pela Microsum, poderão ser inativadas pelo usuário comum
        /// <para>Sim/Não</para> 
        /// </summary>
        [JsonProperty(Order = 4)]
        public string Ativa { get; set; }

        /// <summary>
        /// Texto que descreve a regra
        /// </summary>
        [JsonProperty(Order = 5)]
        public string Descricao { get; set; }

        /// <summary>
        /// Embasamento legal para aplicação da regra
        /// </summary>
        [JsonProperty(Order = 6)]
        public string EmbasamentoLegal { get; set; }

        /// <summary>
        /// Data de início de validade da regra. Apartir de qual data ela passará a ser processada
        /// </summary>
        [JsonProperty(Order = 7)]

        public DateTime? VigenciaInicio { get; set; }

        /// <summary>
        /// Data final da validade da regra. Define até que data ela será processada
        /// </summary>
        [JsonProperty(Order = 8)]
        public DateTime? VigenciaFim { get; set; }

        /// <summary>
        /// Condição para que os manipuladores da regra sejam executados
        /// </summary>
        [JsonProperty(Order = 9)]
        public string Condicao { get; set; }

        /// <summary>
        /// Cenário fiscal, para aplicação da regra
        /// </summary>
        [JsonProperty(Order = 10)]
        public CenarioFiscalRegraVM CenarioFiscal { get; set; }

        /// <summary>
        /// Item fiscal, para o qual a regra deverá ser aplicada (opcional)
        /// </summary>
        [JsonProperty(Order = 11)]
        public ItemFiscalRegraVM ItemFiscal { get; set; }

        /// <summary>
        /// Conjunto de ações a serem executadas no DF-e, caso a condição seja verdadeira
        /// </summary>
        [JsonProperty(Order = 12)]
        public ICollection<ManipuladorVM> Manipuladores { get; set; }

        /// <summary>
        /// Conjunto de regras à serem evitadas, durante o processamento da regra atual
        /// </summary>
        [JsonProperty(Order = 13)]
        public ICollection<string> EvitarRegras { get; set; }
    }
}