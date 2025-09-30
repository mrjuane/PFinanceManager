using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PFinanceDLL.ServicesDAL
{
    public interface IBase<T> : IDisposable
    {
        Task<T> GetItem(int id);
        Task<IEnumerable<T>> GetAllItems(string? name);
        Task<T> Create(T entity);
        Task<T> Update(T entity);
        Task<bool> Delete(int id);
    }
}
