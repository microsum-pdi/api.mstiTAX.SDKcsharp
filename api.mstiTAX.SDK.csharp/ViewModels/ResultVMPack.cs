using api.mstiTAX.SDK.csharp.Enums;
using MessagePack;
using System.Collections.Generic;
using System.Linq;

namespace api.mstiTAX.SDK.csharp.ViewModels
{
    [MessagePackObject]
    public class ResultVMPack<T>
    {
        #region Propriedades

        /// <summary>
        /// Código HTTP da resposta para a requisição
        /// </summary>
        [Key(0)]
        public EHttpStatusCode HttpStatusCode { get; set; }


        /// <summary> 
        /// Lista de mensagens de erros, alertas ou informações
        /// </summary>
        [Key(1)]
        public List<string> Messages { get; set; }


        /// <summary> 
        /// Lista de informações solicitadas
        /// 
        /// <para>Mesmo quando for solicitado apenas um recurso, será devolvido em uma lista</para> 
        /// </summary> 
        [Key(2)]
        public List<T> Data { get; set; }

        #endregion

        #region Construtores

        public ResultVMPack()
        {
            HttpStatusCode = EHttpStatusCode.OK;
            Data = new List<T>();
            Messages = new List<string>();
        }

        #endregion

        #region Métodos acessórios

        /// <summary>
        /// Retorna o primeiro item da lista "Data", convertido para o tipo passado no parâmetro "T"
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <returns></returns>
        public T GetFirstData()
        {
            if (HttpStatusCode == EHttpStatusCode.OK && Data[0] != null)
            {
                return Data.FirstOrDefault();
            }
            else
            {
                return default(T);
            }
        }

        #endregion

        #region BUILDERS

        public ResultVMPack<T> WithStatusCode(EHttpStatusCode statusCode)
        {
            this.HttpStatusCode = statusCode;
            return this;
        }

        public ResultVMPack<T> WithMessage(string message)
        {
            this.Messages.Add(message);
            return this;
        }

        public ResultVMPack<T> WithMessages(List<string> messages)
        {
            this.Messages.AddRange(messages);
            return this;
        }

        public ResultVMPack<T> WithData(T Dado)
        {
            this.Data.Add(Dado);

            return this;
        }

        public ResultVMPack<T> WithDatas(List<T> Dados)
        {
            this.Data.AddRange(Dados);
            return this;
        }

        #endregion
    }
}
