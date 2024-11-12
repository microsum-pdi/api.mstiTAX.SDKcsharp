using api.mstiTAX.SDK.csharp.Resources;
using api.mstiTAX.SDK.csharp.ViewModels.Notifications;
using NJsonSchema.Annotations;
using System.Linq;
using System.Runtime.InteropServices;

namespace api.mstiTAX.SDK.csharp.ViewModels.Shared
{
    [JsonSchemaExtensionData("example",
@"{
""cenarioFiscal"": {     
 ""emitente"": {     
   ""uf"": ""GO"",
   ""contribuinteICMS"": ""Sim"",
   ""regimeTributario"": 1,
   ""lucroRealNaoCumulativo"": ""Não"",
   ""lucroRealCumulativo"": ""Não"",
   ""industrialOuEquiparado"": ""Não"",
   ""indIEDest"": 1,
   ""pCredSN"": 3.5,
   ""camposAdicionais"": [     
     {     
       ""campo"": ""CampoAdicionalTexto"",
       ""tipo"": 0,
       ""valor"": 10     
     }     
   ]     
 },
 ""destinatario"": {     
   ""uf"": ""GO"",
   ""contribuinteICMS"": ""Sim"",
   ""regimeTributario"": 3,
   ""indIEDest"": 1,
   ""pCredSN"": 0,
   ""camposAdicionais"": [     
     {     
       ""campo"": ""CampoAdicionalTexto"",
       ""tipo"": 1,
       ""valor"": ""ValorQualquer""     
     }     
   ]     
 },
 ""finNFe"": 1,
 ""destinacao"": 1,
 ""localDestinacao"": 1,
 ""operacao"": 1,
 ""operacaoInternacional"": ""Não"",
 ""naturezaDaOperacao"": ""Venda teste"",
 ""camposAdicionais"": [     
   {     
     ""campo"": ""CampoAdicionalTexto"",
     ""tipo"": 1,
     ""valor"": ""ValorQualquer""     
   }     
 ]     
},
""itens"": [     
 {     
   ""item"": 1,
   ""codigo"": ""1000000"",
   ""origem"": 0,
   ""ncm"": ""01022110"",
   ""cest"": ""123"",
   ""quantidade"": 3,
   ""valorUnitario"": 10.90,
   ""seguro"": 10,
   ""frete"": 15,
   ""despesas"": 20,
   ""despesasAduaneiras"": 0,
   ""CNPJProdutor"": """",
   ""CodigoSeloIPI"": """",
   ""QuantidadeSeloIPI"": """",
   ""desconto"": 5,
   ""pauta"": 0,
   ""MVA"": 0,
   ""camposAdicionais"": [     
     {     
       ""campo"": ""CodigoGrupo"",
       ""tipo"": 1,
       ""valor"": ""G_123""     
     }     
   ]     
 },
 {     
   ""item"": 2,
   ""codigo"": ""1000000"",
   ""origem"": 0,
   ""ncm"": ""22083010"",
   ""cest"": ""456"",
   ""quantidade"": 4,
   ""valorUnitario"": 55.90,
   ""seguro"": 11,
   ""frete"": 16,
   ""despesas"": 21,
   ""despesasAduaneiras"": 0,
   ""CNPJProdutor"": """",
   ""CodigoSeloIPI"": """",
   ""QuantidadeSeloIPI"": """",
   ""desconto"": 6,
   ""pauta"": 0,
   ""MVA"": 0,
   ""camposAdicionais"": [     
     {     
       ""campo"": ""CodigoGrupo"",
       ""tipo"": 1,
       ""valor"": ""G_123""     
     }     
   ]     
 }     
]
}")]

    [ComVisible(true)]
    [ClassInterface(ClassInterfaceType.AutoDual)]
    [AutoGuid]
    public class OperacaoComercialVM : TaxNotificavel
    {
        public OperacaoComercialVM(
            CenarioFiscalOperacaoComercialVM CenarioFiscal,
            ItemComercialVM[] Itens
        )
        {
            this.CenarioFiscal = CenarioFiscal;
            this.Itens = Itens;

            //Adiciona o CenarioFiscal na lista de itens validaveis
            AddNotifications(CenarioFiscal);

            //Adiciona os Itens na lista de itens validáveis
            for (int i = 0; i < Itens?.Length; i++)
            {
                AddNotifications(Itens[i]);
            }

            ExecutaValidacoes();
        }

        private void ExecutaValidacoes()
        {
            //int numeroAnterior = 0;
            for (int i = 0; i < this.Itens.Length; i++)
            {
                // Verificação para evitar itens com id repetidos
                if (Itens.Where(x => x.Item == Itens[i].Item).Count() > 1)
                {
                    AddNotification("OperacaoComercial.Itens (" + Itens[i].Item + ")", TaxResources.OperacaoComercialIdentificadaDuplicacaoDeItem);
                }
            }
        }

        public CenarioFiscalOperacaoComercialVM CenarioFiscal { get; private set; }

        public ItemComercialVM[] Itens { get; private set; }
    }
}