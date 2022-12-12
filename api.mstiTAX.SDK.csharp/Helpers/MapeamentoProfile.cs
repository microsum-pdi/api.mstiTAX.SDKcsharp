using api.mstiTAX.SDK.csharp.Services.Formulas.ViewModels.Input;
using api.mstiTAX.SDK.csharp.Services.Shared.ViewModels.Input;
using api.mstiTAX.SDK.csharp.Services.Shared.ViewModels.Output;
using AutoMapper;
using static api.mstiTAX.SDK.csharp.Services.Shared.ViewModels.Input.ItemFiscalVM;

namespace api.mstiTAX.SDK.csharp.Helpers
{
    public class MapeamentoProfile
    {
        private static MapperConfiguration config;
        private static IMapper mapper;

        static MapeamentoProfile()
        {
            config = new MapperConfiguration(cfg =>
            {
                //CampoAdicionalVM <=> CampoAdicionalMP
                cfg.CreateMap<CampoAdicionalVM, CampoAdicionalMP>().ReverseMap();

                //ManipuladorVM <=> ManipuladorMP
                cfg.CreateMap<ManipuladorVM, ManipuladorMP>().ReverseMap();

                //EntidadeComercialVM <=> EntidadeComercialMP
                cfg.CreateMap<EntidadeComercialVM, EntidadeComercialMP>().ReverseMap();

                //ItemComercialVM <=> ItemComercialMP
                cfg.CreateMap<ItemComercialVM, ItemComercialMP>().ReverseMap();

                //ItemFiscalRegraVM <=> ItemFiscalRegraMP
                cfg.CreateMap<ItemFiscalRegraVM, ItemFiscalRegraMP>().ReverseMap();

                //CenarioFiscalOperacaComercialVM <=> CenarioFiscalMP
                cfg.CreateMap<CenarioFiscalOperacaoComercialVM, CenarioFiscalMP>().ReverseMap();

                //CenarioFiscalRegraVM <=> CenarioFiscalMP
                cfg.CreateMap<CenarioFiscalRegraVM, CenarioFiscalMP>().ReverseMap();

                //OperacaoComercialVM <=> OperacaoComercialMP
                cfg.CreateMap<OperacaoComercialVM, OperacaoComercialMP>().ReverseMap();

                //FormulaImpostoMP <=> FormulaImpostoVM
                cfg.CreateMap<FormulaImpostoMP, FormulaImpostoVM>().ReverseMap();

                //RegraFiscalMP => RegraFiscalVM
                cfg.CreateMap<RegraFiscalMP, RegraFiscalVM>().ReverseMap();

                #region Entidades presentes dentro de OperacaoFiscalVM

                //ICMSTot <=> ICMSTotMP
                cfg.CreateMap<ICMSTot, ICMSTotMP>().ReverseMap();

                //ISSQNtot <=> ISSQNtotMP
                cfg.CreateMap<ISSQNtot, ISSQNtotMP>().ReverseMap();

                //Total <=> TotalMP => Entidade Presente dentro de OperacaoFiscalVM
                cfg.CreateMap<Total, TotalMP>().ReverseMap();

                //VariaveisFiscais <=> VariaveisFiscaisMP
                cfg.CreateMap<VariaveisFiscais, VariaveisFiscaisMP>().ReverseMap();

                //ImpostoVM <=> ImpostoMP
                cfg.CreateMap<ImpostoVM, ImpostoMP>().ReverseMap();

                //ItemFiscalVM <=> ItemFiscalMP
                cfg.CreateMap<ItemFiscalVM, ItemFiscalMP>().ReverseMap();

                //OperacaoFiscalVM <=> OperacaoFiscalMP
                cfg.CreateMap<OperacaoFiscalVM, OperacaoFiscalMP>().ReverseMap();

                #endregion

                //AplicarRegrasFiscaisRespostaVM <=> AplicarRegrasFiscaisRespostaMP
                cfg.CreateMap<AplicarRegrasFiscaisRespostaVM, AplicarRegrasFiscaisRespostaMP>().ReverseMap();

            });
        }

        public static IMapper GetMapper()
        {
            if (mapper == null)
            {
                mapper = config.CreateMapper();
            }

            return mapper;
        }

    }
}
