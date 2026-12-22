using Domain.Entities;
using Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure
{
    public class GenericRepository<T> : IGenericRepository<T> where T : class, IEntityId
    {
        private readonly WalletDbContext _context = null;
        public GenericRepository(WalletDbContext Context)
        {
            _context = Context;
        }
        public async Task<T?> GetByIdAsync(Guid Id)
        {
            return await _context.Set<T>().FirstOrDefaultAsync(e => e.Id == Id);
        }

        public async Task<bool> AddAsync(T YourEntity)
        {
            await _context.Set<T>().AddAsync(YourEntity);
            var rows = await _context.SaveChangesAsync();
            return  rows> 0;
        }
        
        public async Task<T> UpdateAsync(T YourEntity)
        {
             _context.Set<T>().Update(YourEntity);  
            await _context.SaveChangesAsync();
            return YourEntity; 
        }

        public async Task RemoveAsync(T YourEntity)
        {
             _context.Set<T>().Remove(YourEntity);

             await _context.SaveChangesAsync(); 
        }
    }
}
