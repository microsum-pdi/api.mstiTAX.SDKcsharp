using MessagePack;

namespace api.mstiTAX.SDK.csharp.Services.Shared.ViewModels.Output
{
    [MessagePackObject]
    public class AplicarRegrasFiscaisRespostaMP
    {

        [Key(0)]
        public List<string> RegrasAplicadasAosItens { get; set; }

        [Key(1)]
        public List<string> RegrasAplicadasGlobalmente { get; set; }

        [Key(2)]
        public OperacaoFiscalMP OperacaoFiscal { get; set; }

    }

    [MessagePackObject]
    public class OperacaoFiscalMP
    {
        [Key(0)]
        public ICollection<ItemFiscalMP> Itens { get; set; }

        [Key(1)]
        public TotalMP Total { get; set; }

        [Key(2)]
        public dynamic infAdic { get; set; }

    }

    [MessagePackObject]
    public class TotalMP
    {
        [Key(0)]
        public ICMSTotMP ICMSTot { get; set; }

        [Key(1)]
        public ISSQNtotMP ISSQNtot { get; set; }

    }

    [MessagePackObject]
    public class ICMSTotMP
    {
        [Key(0)]
        public decimal vBC { get; set; } = 0;

        [Key(1)]
        public decimal vICMS { get; set; } = 0;

        [Key(2)]
        public decimal vICMSDeson { get; set; } = 0;

        [Key(3)]
        public decimal vFCPUFDest { get; set; }

        [Key(4)]
        public decimal vICMSUFDest { get; set; }

        [Key(5)]
        public decimal vICMSUFRemet { get; set; }

        [Key(6)]
        public decimal vFCP { get; set; } = 0;

        [Key(7)]
        public decimal vBCST { get; set; } = 0;

        [Key(8)]
        public decimal vST { get; set; } = 0;

        [Key(9)]
        public decimal vFCPST { get; set; } = 0;

        [Key(10)]
        public decimal vFCPSTRet { get; set; } = 0;

        [Key(11)]
        public decimal vProd { get; set; } = 0;

        [Key(12)]
        public decimal vFrete { get; set; } = 0;

        [Key(13)]
        public decimal vSeg { get; set; } = 0;

        [Key(14)]
        public decimal vDesc { get; set; } = 0;

        [Key(15)]
        public decimal vII { get; set; } = 0;

        [Key(16)]
        public decimal vIPI { get; set; } = 0;

        [Key(17)]
        public decimal vIPIDevol { get; set; } = 0;

        [Key(18)]
        public decimal vPIS { get; set; } = 0;

        [Key(19)]
        public decimal vCOFINS { get; set; } = 0;

        [Key(20)]
        public decimal vOutro { get; set; } = 0;

        [Key(21)]
        public decimal vNF { get; set; } = 0;

        [Key(22)]
        public decimal vTotTrib { get; set; } = 0;
    }

    [MessagePackObject]
    public class ISSQNtotMP
    {
        [Key(0)]
        public decimal vServ { get; set; } = 0;

        [Key(1)]
        public decimal vBC { get; set; } = 0;

        [Key(2)]
        public decimal vISS { get; set; } = 0;

        [Key(3)]
        public decimal vPIS { get; set; } = 0;

        [Key(4)]
        public decimal vCOFINS { get; set; } = 0;

        [Key(5)]
        public string dCompet { get; set; } = "";

        [Key(6)]
        public decimal vDeducao { get; set; } = 0;

        [Key(7)]
        public decimal vOutro { get; set; } = 0;

        [Key(8)]
        public decimal vDescIncond { get; set; } = 0;

        [Key(9)]
        public decimal vDescCond { get; set; } = 0;

        [Key(10)]
        public decimal vISSRet { get; set; } = 0;

        [Key(11)]
        public int cRegTrib { get; set; } = 0;
    }

    [MessagePackObject]
    public class ItemFiscalMP
    {
        [Key(0)]
        public int Item { get; set; }

        [Key(1)]
        public dynamic Prod { get; set; }

        [Key(2)]
        public ImpostoMP Imposto { get; set; }
    }

    [MessagePackObject]
    public class ImpostoMP
    {
        [Key(0)]
        public dynamic ICMS { get; set; }

        [Key(1)]
        public dynamic IPI { get; set; }

        [Key(2)]
        public dynamic II { get; set; }

        [Key(3)]
        public dynamic PIS { get; set; }

        [Key(4)]
        public dynamic COFINS { get; set; }

        [Key(5)]
        public dynamic ICMSUFDest { get; set; }

        [Key(6)]
        public VariaveisFiscaisMP VariaveisFiscais { get; set; }
    }

    [MessagePackObject]
    public class VariaveisFiscaisMP
    {
        #region Atributos do item fiscal

        [Key(0)]
        public string @CFOP { get; set; } = "";

        [Key(1)]
        public string @CEST { get; set; } = "";

        #endregion

        #region Variáveis do ICMS

        [Key(2)]
        public string @ICMS_CST { get; set; } = "";

        [Key(3)]
        public int @ICMS_modBC { get; set; }

        [Key(4)]
        public decimal @ICMS_pRedBC { get; set; }

        [Key(5)]
        public decimal @ICMS_vICMSDeson { get; set; }

        [Key(6)]
        public int @ICMS_motDesICMS { get; set; }

        [Key(7)]
        public decimal @ICMS_vBC { get; set; }

        [Key(8)]
        public decimal @ICMS_pICMS { get; set; }

        [Key(9)]
        public decimal @ICMS_vICMSOp { get; set; }

        [Key(10)]
        public decimal @ICMS_pDif { get; set; }

        [Key(11)]
        public decimal @ICMS_vICMSDif { get; set; }

        [Key(12)]
        public decimal @ICMS_vICMS { get; set; }

        [Key(13)]
        public int @ICMS_modBCST { get; set; }

        [Key(14)]
        public decimal @ICMS_pMVAST { get; set; }

        [Key(15)]
        public decimal @ICMS_vBCST { get; set; }

        [Key(16)]
        public decimal @ICMS_pRedBCST { get; set; }

        [Key(17)]
        public decimal @ICMS_pICMSST { get; set; }

        [Key(18)]
        public decimal @ICMS_vICMSST { get; set; }

        #endregion

        #region Variáveis do ICMS Interestadual

        [Key(19)]
        public decimal @ICMS_Inter_vBCUFDest { get; set; }

        [Key(20)]
        public decimal @ICMS_Inter_pFCPUFDest { get; set; }

        [Key(21)]
        public decimal @ICMS_Inter_pICMSUFDest { get; set; }

        [Key(22)]
        public decimal @ICMS_Inter_pICMSInter { get; set; }

        [Key(23)]
        public decimal @ICMS_Inter_pICMSInterPart { get; set; } = 100;

        [Key(24)]
        public decimal @ICMS_Inter_vFCP { get; set; }

        [Key(25)]
        public decimal @ICMS_Inter_vFCPST { get; set; }

        [Key(26)]
        public decimal @ICMS_Inter_vFCPSTRet { get; set; }

        [Key(27)]
        public decimal @ICMS_Inter_vFCPUFDest { get; set; }

        [Key(28)]
        public decimal @ICMS_Inter_vICMSUFDest { get; set; }

        [Key(29)]
        public string @ICMS_Inter_DifalPorDentro { get; set; }

        [Key(30)]
        public decimal @ICMS_Inter_vICMSUFRemet { get; set; } = 0;

        #endregion

        #region Variáveis do Simples Nacional

        [Key(31)]
        public string @SN_CSOSN { get; set; } = "";

        [Key(32)]
        public decimal @SN_pCredSN { get; set; }

        [Key(33)]
        public decimal @SN_vCredICMSSN { get; set; }

        #endregion

        #region Variáveis do IPI

        [Key(34)]
        public string @IPI_cEnq { get; set; } = "";

        [Key(35)]
        public string @IPI_CNPJProd { get; set; } = "";

        [Key(36)]
        public string @IPI_cSelo { get; set; } = "";

        [Key(37)]
        public string @IPI_qSelo { get; set; } = "";

        [Key(38)]
        public string @IPI_CST { get; set; } = "";

        [Key(39)]
        public decimal @IPI_vBC { get; set; }

        [Key(40)]
        public decimal @IPI_pIPI { get; set; }

        [Key(41)]
        public decimal @IPI_qUnid { get; set; }

        [Key(42)]
        public decimal @IPI_vUnid { get; set; }

        [Key(43)]
        public decimal @IPI_vIPI { get; set; }

        [Key(44)]
        public decimal @IPI_vIPIDevol { get; set; }

        #endregion

        #region Variáveis do II

        [Key(45)]
        public decimal @II_vBC { get; set; }

        [Key(46)]
        public decimal @II_pII { get; set; }

        [Key(47)]
        public decimal @II_vDespAdu { get; set; }

        [Key(48)]
        public decimal @II_vII { get; set; }

        [Key(49)]
        public decimal @IPI_vIOF { get; set; }

        #endregion

        #region Variáveis do PIS

        [Key(50)]
        public string @PIS_CST { get; set; } = "";

        [Key(51)]
        public decimal @PIS_vBC { get; set; }

        [Key(52)]
        public decimal @PIS_pPIS { get; set; }

        [Key(53)]
        public decimal @PIS_qBCProd { get; set; }

        [Key(54)]
        public decimal @PIS_vAliqProd { get; set; }

        [Key(55)]
        public decimal @PIS_vPIS { get; set; }

        #endregion

        #region Variáveis da COFINS

        [Key(56)]
        public string @COFINS_CST { get; set; } = "";

        [Key(57)]
        public decimal @COFINS_vBC { get; set; }

        [Key(58)]
        public decimal @COFINS_pCOFINS { get; set; }

        [Key(59)]
        public decimal @COFINS_qBCProd { get; set; }

        [Key(60)]
        public decimal @COFINS_vAliqProd { get; set; }

        [Key(61)]
        public decimal @COFINS_vCOFINS { get; set; }

        #endregion

        #region Variáveis do ISSQN

        [Key(62)]
        public decimal @ISSQN_vBC { get; set; }

        [Key(63)]
        public decimal @ISSQN_vAliq { get; set; }

        [Key(64)]
        public string @ISSQN_cMunFG { get; set; } = "";

        [Key(65)]
        public string @ISSQN_cListServ { get; set; } = "";

        [Key(66)]
        public decimal @ISSQN_vDeducao { get; set; }

        [Key(67)]
        public decimal @ISSQN_vOutro { get; set; }

        [Key(68)]
        public decimal @ISSQN_vDescIncond { get; set; }

        [Key(69)]
        public decimal @ISSQN_vDescCond { get; set; }

        [Key(70)]
        public decimal @ISSQN_vISSRet { get; set; }

        [Key(71)]
        public int @ISSQN_indISS { get; set; }

        [Key(72)]
        public string @ISSQN_cServico { get; set; } = "";

        [Key(73)]
        public string @ISSQN_cMun { get; set; } = "";

        [Key(74)]
        public string @ISSQN_cPais { get; set; } = "";

        [Key(75)]
        public string @ISSQN_nProcesso { get; set; } = "";

        [Key(76)]
        public int @ISSQN_indIncentivo { get; set; }

        #endregion

        [Key(77)]
        public decimal @vTotTrib { get; set; }

    }
}
