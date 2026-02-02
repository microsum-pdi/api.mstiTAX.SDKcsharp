using api.mstiTAX.SDK.csharp.Enums;
using api.mstiTAX.SDK.csharp.ViewModels.Shared;
using System;

namespace api.mstiTAX.SDK.csharp.ViewModels.NFSe
{
    public class RegraFiscalNFSeFiltroVM : FiltroGenerico
    {
        public RegraFiscalNFSeFiltroVM()
        {
            CenarioFiscal = new CenarioFiscalRegraNFSeFiltroVM();
            ItemFiscal = new ItemFiscalRegraNFSeFiltroVM();
            Manipulador = new ManipuladorFiltroVM();
        }

        /// <summary>
        /// Indica que esta é uma regra padrão, definida pela Microsum
        /// <para>Sim/Não</para> 
        /// </summary>        
        public string Padrao { get; set; } = "";

        public TaxETipoRegraNFSe? Tipo { get; set; }

        /// <summary>
        /// Indica se a regra está ativa ou inativa
        /// Regras padrões, definidas pela Microsum, poderão ser inativadas pelo usuário comum
        /// <para>Sim/Não</para> 
        /// </summary>
        public string Ativa { get; set; } = "";

        /// <summary>
        /// Texto que descreve a regra
        /// </summary>
        public string Descricao { get; set; } = "";

        /// <summary>
        /// Embasamento legal para aplicação da regra
        /// </summary>
        public string EmbasamentoLegal { get; set; } = "";

        /// <summary>
        /// Data de início de validade da regra. Apartir de qual data ela passará a ser processada
        /// </summary>

        public DateTime? VigenciaInicio { get; set; }

        /// <summary>
        /// Data final da validade da regra. Define até que data ela será processada
        /// </summary>
        public DateTime? VigenciaFim { get; set; }

        /// <summary>
        /// Cenário fiscal, para aplicação da regra
        /// </summary>
        public CenarioFiscalRegraNFSeFiltroVM CenarioFiscal { get; set; }

        /// <summary>
        /// Item fiscal, para o qual a regra deverá ser aplicada (opcional)
        /// </summary>
        public ItemFiscalRegraNFSeFiltroVM ItemFiscal { get; set; }

        public ManipuladorFiltroVM Manipulador { get; set; }

        /// <summary>
        /// Regra à ser evitada
        /// </summary>
        public string EvitarRegra { get; set; } = "";
    }

    public class ManipuladorFiltroVM
    {
        /// <summary>
        /// Caminho do nó do JSON a ser modificado
        /// </summary>
        public string Campo { get; set; } = "";

        /// <summary> 
        /// Valor a ser aplicado
        public string Valor { get; set; } = "";
    }

    public class CenarioFiscalRegraNFSeFiltroVM
    {
        public CenarioFiscalRegraNFSeFiltroVM()
        {
            Prestador = new EntidadeComercialNFSeFiltroVM();
            Tomador = new EntidadeComercialNFSeFiltroVM();
        }

        /// <summary> 
        /// Natureza da operação
        /// </summary> 
        public string NaturezaDaOperacao { get; set; } = "";

        public EntidadeComercialNFSeFiltroVM Prestador { get; set; }

        public EntidadeComercialNFSeFiltroVM Tomador { get; set; }
    }

    public class EntidadeComercialNFSeFiltroVM
    {
        public string CodigoCidade { get; set; }

        public string CodigoPais { get; set; }

        /// <summary>
        /// Tipo da pessoa: 'Física' ou 'Jurídica'
        /// </summary>
        public string PessoaTipo { get; set; }
    }

    public class ItemFiscalRegraNFSeFiltroVM
    {
        /// <summary>
        /// Código de Tributação Nacional
        /// </summary>
        public string cTribNac { get; set; }

        /// <summary>
        /// Código de Tributação Municipal
        /// </summary>
        public string cTribMun { get; set; }

        /// <summary>
        /// Código da Nomenclatura Brasileira de Serviços (NBS)
        /// </summary>
        public string cNBS { get; set; }
    }
}