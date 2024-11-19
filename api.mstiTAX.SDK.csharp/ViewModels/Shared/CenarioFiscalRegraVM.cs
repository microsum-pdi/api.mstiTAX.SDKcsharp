namespace api.mstiTAX.SDK.csharp.ViewModels.Shared
{
    /// <summary>
    /// Cenário fiscal armazenado dentro das regras tributárias
    /// A validação aqui é mais simples, pois podem ser armazenadas regras genéricas 
    /// onde a maioria dos atributos podem ser nulos
    /// </summary>
    public class CenarioFiscalRegraVM : CenarioFiscalBaseVM
    {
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