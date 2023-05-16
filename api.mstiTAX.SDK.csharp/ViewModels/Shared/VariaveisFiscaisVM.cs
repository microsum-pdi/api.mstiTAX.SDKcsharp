using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace api.mstiTAX.SDK.csharp.ViewModels.Shared
{
    public class VariaveisFiscaisVM
    {
        public string @CFOP { get; set; }
        public string @CEST { get; set; }
        public string @ICMS_CST { get; set; }
        public decimal @ICMS_modBC { get; set; }
        public decimal @ICMS_pRedBC { get; set; }
        public decimal @ICMS_vICMSDeson { get; set; }
        public decimal @ICMS_motDesICMS { get; set; }
        public decimal @ICMS_vBC { get; set; }
        public decimal @ICMS_pICMS { get; set; }
        public decimal @ICMS_vICMSOp { get; set; }
        public decimal @ICMS_pDif { get; set; }
        public decimal @ICMS_vICMSDif { get; set; }
        public decimal @ICMS_vICMS { get; set; }
        public decimal @ICMS_modBCST { get; set; }
        public decimal @ICMS_pMVAST { get; set; }
        public decimal @ICMS_vBCST { get; set; }
        public decimal @ICMS_pRedBCST { get; set; }
        public decimal @ICMS_pICMSST { get; set; }
        public decimal @ICMS_vICMSST { get; set; }
        public decimal @ICMS_Inter_vBCUFDest { get; set; }
        public decimal @ICMS_Inter_pFCPUFDest { get; set; }
        public decimal @ICMS_Inter_pICMSUFDest { get; set; }
        public decimal @ICMS_Inter_pICMSInter { get; set; }
        public decimal @ICMS_Inter_pICMSInterPart { get; set; }
        public decimal @ICMS_Inter_vFCP { get; set; }
        public decimal @ICMS_Inter_vFCPST { get; set; }
        public decimal @ICMS_Inter_vFCPSTRet { get; set; }
        public decimal @ICMS_Inter_vFCPUFDest { get; set; }
        public decimal @ICMS_Inter_vICMSUFDest { get; set; }
        public string @ICMS_Inter_DifalPorDentro { get; set; }
        public decimal @ICMS_Inter_vICMSUFRemet { get; set; }
        public string @SN_CSOSN { get; set; }
        public decimal @SN_pCredSN { get; set; }
        public decimal @SN_vCredICMSSN { get; set; }
        public string @IPI_cEnq { get; set; }
        public string @IPI_CNPJProd { get; set; }
        public string @IPI_cSelo { get; set; }
        public string @IPI_qSelo { get; set; }
        public string @IPI_CST { get; set; }
        public decimal @IPI_vBC { get; set; }
        public decimal @IPI_pIPI { get; set; }
        public decimal @IPI_qUnid { get; set; }
        public decimal @IPI_vUnid { get; set; }
        public decimal @IPI_vIPI { get; set; }
        public decimal @IPI_vIPIDevol { get; set; }
        public decimal @II_vBC { get; set; }
        public decimal @II_vIOF { get; set; }
        public decimal @II_pII { get; set; }
        public decimal @II_vDespAdu { get; set; }
        public decimal @II_vII { get; set; }
        public string @PIS_CST { get; set; }
        public decimal @PIS_vBC { get; set; }
        public decimal @PIS_pPIS { get; set; }
        public decimal @PIS_qBCProd { get; set; }
        public decimal @PIS_vAliqProd { get; set; }
        public decimal @PIS_vPIS { get; set; }
        public string @COFINS_CST { get; set; }
        public decimal @COFINS_vBC { get; set; }
        public decimal @COFINS_pCOFINS { get; set; }
        public decimal @COFINS_qBCProd { get; set; }
        public decimal @COFINS_vAliqProd { get; set; }
        public decimal @COFINS_vCOFINS { get; set; }
        public decimal @ISSQN_vBC { get; set; }
        public decimal @ISSQN_vAliq { get; set; }
        public string @ISSQN_cMunFG { get; set; }
        public string @ISSQN_cListServ { get; set; }
        public decimal @ISSQN_vDeducao { get; set; }
        public decimal @ISSQN_vOutro { get; set; }
        public decimal @ISSQN_vDescIncond { get; set; }
        public decimal @ISSQN_vDescCond { get; set; }
        public decimal @ISSQN_vISSRet { get; set; }
        public decimal @ISSQN_indISS { get; set; }
        public string @ISSQN_cServico { get; set; }
        public string @ISSQN_cMun { get; set; }
        public string @ISSQN_cPais { get; set; }
        public string @ISSQN_nProcesso { get; set; }
        public decimal @ISSQN_indIncentivo { get; set; }
        public decimal @vTotTrib { get; set; }
    }
}