using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Interfaces
{
    public interface IGenericRepository<T>
     where T : class, IEntityId 
    {
        Task<T?> GetByIdAsync(Guid Id);
        Task<bool> AddAsync(T YourEntity);
        Task<T> UpdateAsync(T YourEntity);
        Task RemoveAsync(T YourEntity);
    }
}
