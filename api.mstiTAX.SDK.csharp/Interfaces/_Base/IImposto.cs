using api.mstiTAX.SDK.csharp.ViewModels;

namespace api.mstiTAX.SDK.csharp.Interfaces
{
    public interface IImposto<T> where T : class
    {
        public Task<ResultVM<T>> Incluir(T formula);


        public Task<ResultVM<T>> Duplicar(string id);


        public Task<ResultVM<T>> Atualizar(T formula);


        public Task<ResultVM<string>> Delete(string id);


        public Task<ResultVM<T>> GetById(string id);


        public Task<ResultVM<T>> GetAll(int limit = 100, int skip = 0, string filter = "");
    }
}
