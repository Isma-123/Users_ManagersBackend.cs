using e_CommerceBackend.cs.Reponses.cs;
using System.Linq.Expressions;


namespace e_CommerceBackend.cs.IGenericInterfacesc.s
{
    public interface IGenericInterfaces<T> where T : class 
    {
        public Task<Result<T>> SaveAsync(T entity);
        public Task<Result<T>> DeleteAsync(T entity);    
        public Task<Result<T>> UpdateAsync(T entity);
        public Task<Result<IEnumerable<T>>> GetAllAsync();
        public Task<Result<T>> GetValueByIdAsync(int id);
        public Task<bool?> ExistAsync(Expression<Func<T, bool?>> expression); 
    }
   
}
