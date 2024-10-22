using api.mstiTAX.SDK.csharp.Extensions;
using System;
using System.Linq;
using System.Web;

namespace api.mstiTAX.SDK.csharp.ViewModels.Shared
{
    public abstract class FiltroGenerico
    {
        /// <summary>
        /// Quantidade de registros a serem recuperados
        /// </summary>
        public int? Limit { get; set; }

        /// <summary>
        /// Número da página de dados
        /// </summary>
        public int? Skip { get; set; }

        /// <summary>
        /// Termo de pesquisa genérico
        /// </summary>
        public string Filter { get; set; } = "";

        /// <summary>
        /// Serializa apenas as propriedades preenchidas, em formato de QueryString
        /// <para></para>
        /// 
        /// Ex.: 
        /// </summary>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public string ToQueryString()
        {
            try
            {
                var properties = from p in GetType().GetProperties()
                                 where p.GetValue(this, null) != null
                                 && !(p.PropertyType == typeof(string) && string.IsNullOrEmpty(p.GetValue(this, null).ToString()))
                                 && !(p.PropertyType.IsClass && IsObjectEmpty(p.GetValue(this, null)))
                                 select p.Name + "=" + HttpUtility.UrlEncode(p.GetValue(this, null).ToString());

                return string.Join("&", properties.ToArray());
            }
            catch (Exception ex)
            {
                throw new Exception("Erro ao montar QueryString." + ex.TaxGetAllInnerExceptionMessages());
            }
        }

        private bool IsObjectEmpty(object obj)
        {
            return obj.GetType().GetProperties().All(p => !p.GetIndexParameters().Any() && (p.GetValue(obj) == null
                    || (p.PropertyType == typeof(string) && string.IsNullOrEmpty(p.GetValue(obj).ToString()))
                    || (p.PropertyType.IsClass && IsObjectEmpty(p.GetValue(obj)))));
        }
    }
}