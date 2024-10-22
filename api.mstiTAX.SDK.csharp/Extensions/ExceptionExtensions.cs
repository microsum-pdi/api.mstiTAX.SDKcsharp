using System;

namespace api.mstiTAX.SDK.csharp.Extensions
{
    public static class ExceptionExtensions
    {
        /// <summary>
        /// Obtém todas as mensagens de erro das InnerExceptions encadeadas
        /// </summary>
        /// <param name="ex"></param>
        /// <returns></returns>
        public static string TaxGetAllInnerExceptionMessages(this Exception ex)
        {
            if (ex == null) { return ""; }
            if (ex?.InnerException != null)
            {
                return ex?.Message;
            }
            else
            {
                return ex?.Message + "\n" + TaxGetAllInnerExceptionMessages(ex?.InnerException);
            }
        }
    }
}
