using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace api.mstiTAX.SDK.csharp.Extensions
{
    public static class ExceptionExtensions
    {
        /// <summary>
        /// Obtém todas as mensagens de erro das InnerExceptions encadeadas
        /// </summary>
        /// <param name="ex"></param>
        /// <returns></returns>
        public static string GetAllInnerExceptionMessage(this Exception ex)
        {
            if(ex?.InnerException != null)
            {
                return ex?.Message;
            }
            else
            {
                return ex?.Message + "\n" + GetAllInnerExceptionMessage(ex?.InnerException);
            }
        }
    }
}
