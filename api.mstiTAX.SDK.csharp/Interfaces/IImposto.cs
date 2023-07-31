using api.mstiTAX.SDK.csharp.ViewModels;

namespace api.mstiTAX.SDK.csharp.Interfaces
{
    public interface IImposto<T> where T : class
    {
        /// <summary>
        /// Cadastra uma nova fórmula de cálculo de imposto.
        /// </summary>
        /// <returns></returns>
        public Task<TaxResultVM<T>> Incluir(T formula);

        /// <summary>
        /// Duplica uma fórmula de cálculo de imposto.
        /// </summary>
        /// <returns></returns>
        public Task<TaxResultVM<T>> Duplicar(string id);

        /// <summary>
        /// Atualiza uma fórmula de cálculo de imposto.
        /// </summary>
        /// <returns></returns>
        public Task<TaxResultVM<T>> Atualizar(T formula);

        /// <summary>
        /// Apaga uma fórmula específica.
        /// </summary>
        /// <returns></returns>
        public Task<TaxResultVM<string>> Delete(string id);

        /// <summary>
        /// Obtem uma regra fiscal da NF-e, através do id do documento
        /// </summary>
        /// <returns></returns>
        public Task<TaxResultVM<T>> GetById(string id);

        /// <summary>
        /// Obtem todas as fórmulas de impostos cadastradas.
        /// </summary>
        /// <returns></returns>
        public Task<TaxResultVM<T>> GetAll(int limit = 100, int skip = 0, string filter = "");
    }
}
