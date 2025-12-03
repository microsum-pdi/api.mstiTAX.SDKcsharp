using System.Runtime.InteropServices;

namespace api.mstiTAX.SDK.csharp.ViewModels.NFSe
{
    [ComVisible(true)]
    [ClassInterface(ClassInterfaceType.AutoDual)]
    [AutoGuid]
    public class AplicarRegrasFiscaisNFSeRespostaVM
    {
        /// <summary> 
        /// Lista de regras fiscais que foram aplicadas aos itens da operação fiscal
        /// <para></para> 
        /// Exemplo:
        /// "63593c907c043fcfc8fd4bbc - MSTI-Alíquota padrão do ISS de: Goiânia para: Goiânia (1, 2, 3, 4, 5)"
        /// <para></para> 
        /// 
        /// <para>63593c907c043fcfc8fd4bbc                               - Id da regra</para> 
        /// <para>MSTI-Alíquota padrão do ISS de: Goiânia para: Goiânia  - Descrição da regra</para> 
        /// <para>(1, 2, 3, 4, 5)                                        - Itens nos quais a regra foi aplicada</para> 
        /// </summary> 
        public string[] RegrasAplicadasAosItens { get; set; } = new string[0];

        /// <summary>
        /// Lista de regras fiscais que foram aplicadas a operação fiscal (cabeçalho ou rodapé). Fora da região de detalhes (itens)
        /// </summary>
        public string[] RegrasAplicadasGlobalmente { get; set; } = new string[0];

        public OperacaoFiscalNFSeVM OperacaoFiscal { get; set; }
    }
}
