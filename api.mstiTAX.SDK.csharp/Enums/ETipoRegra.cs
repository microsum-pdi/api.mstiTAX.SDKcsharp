using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace api.mstiTAX.SDK.csharp.Enums
{
    /// <summary> 
    /// Tipo da regra (Geral ou Itens) 
    /// 
    /// <para>O processamento das regras ocorrerá na seguinte sequência:</para> 
    /// 
    /// <para>1 - Aliquota       - Manipulam as variáveis fiscais que representam as alíquotas dos impostos;</para> 
    /// <para>2 - BaseDeCalculo  - Manipulam as variáveis fiscais que representam as bases de cálculo dos impostos;</para> 
    /// <para>3 - Imposto        - Manipulam as variáveis fiscais que representam os valores dos impostos;</para> 
    /// <para>4 - DIFAL          - ;</para> 
    /// <para>5 - Item           - Regras que manipulam os itens (produtos ou serviços) da operação fiscal. </para> 
    /// <para>    Ex.: CFOP, bases de cálculo, alíquotas, impostos, etc.</para> 
    /// <para>6 - OperacaoFiscal - Manipulam o cabeçalho ou rodapé da operação fiscal.</para> 
    /// </summary> 
    public enum ETipoRegra
    {
        /// <summary>
        /// Aliquota - Manipulam as variáveis fiscais que representam as alíquotas dos impostos
        /// </summary>
        [EnumMember(Value = "Aliquota")]
        Aliquota = 1,

        /// <summary>
        /// BaseDeCalculo - Manipulam as variáveis fiscais que representam as bases de cálculo dos impostos
        /// </summary>
        [EnumMember(Value = "BaseDeCalculo")]
        BaseDeCalculo = 2,

        /// <summary>
        /// Imposto - Manipulam as variáveis fiscais que representam os valores dos impostos
        /// </summary>
        [EnumMember(Value = "Imposto")]
        Imposto = 3,

        /// <summary>
        /// DIFAL - Diferencial de Alíquotas ou ICMS Interestadual
        /// </summary>
        [EnumMember(Value = "DIFAL")]
        DIFAL = 4,

        /// <summary>
        /// <para>Item - Regras que manipulam os itens (produtos ou serviços) da operação fiscal. </para> 
        /// <para>       Ex.: CFOP, bases de cálculo, alíquotas, impostos, etc.</para> 
        /// </summary>
        [EnumMember(Value = "Item")]
        Item = 5,

        /// <summary>
        /// OperacaoFiscal - Manipulam o cabeçalho ou rodapé da operação fiscal
        /// </summary>
        [EnumMember(Value = "OperacaoFiscal")]
        OperacaoFiscal = 6
    }
}