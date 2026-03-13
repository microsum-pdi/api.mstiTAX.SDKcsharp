using api.mstiTAX.SDK.csharp.Extensions;
using System;
using System.Collections.Generic;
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
                var properties = GetRecursiveProperties(this);
                return string.Join("&", properties);
            }
            catch (Exception ex)
            {
                throw new Exception("Erro ao montar QueryString: " + ex.TaxGetAllInnerExceptionMessages());
            }
        }

        private List<string> GetRecursiveProperties(object obj, string prefix = "")
        {
            var result = new List<string>();
            if (obj == null) return result;

            var props = obj.GetType().GetProperties();

            foreach (var it in props)
            {
                var value = it.GetValue(obj, null);
                if (value == null) continue;

                string name = string.IsNullOrEmpty(prefix) ? it.Name : $"{prefix}.{it.Name}";

                if (it.PropertyType == typeof(string) || it.PropertyType.IsValueType)
                {
                    if (!(it.PropertyType == typeof(string) && string.IsNullOrWhiteSpace(value.ToString())))
                        result.Add($"{name}={HttpUtility.UrlEncode(value.ToString())}");
                }
                else if (it.PropertyType.IsClass)
                    result.AddRange(GetRecursiveProperties(value, name));
            }

            return result;
        }
    }
}