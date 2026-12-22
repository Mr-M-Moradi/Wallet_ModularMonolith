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
    //interfaceپیاده سازی 
    public class GenericRepository<T> : IGenericRepository<T> where T : class, IEntityId
    {
        private readonly WalletDbContext _context = null;
        //private readonly DbSet<Wallet> _DbWallets;
        public GenericRepository(WalletDbContext Context)
        {
            _context = Context;
            //_DbWallets = Context.Wallets;
        }


        public async Task<T?> GetByIdAsync(Guid Id)
        {
            //try { } 
            //catch { throw new ArgumentException("ولت پیدا نشد"); }

            return await _context.Set<T>().FirstOrDefaultAsync(e => e.Id == Id);
        }

        public async Task<bool> AddAsync(T YourEntity)
        {
            await _context.Set<T>().AddAsync(YourEntity);  //_DbWallets.Add(newWallet);
            var rows = await _context.SaveChangesAsync();
            //try { } 
            //catch { throw new ArgumentException("ولت ذخیره نشد"); }
            return  rows> 0; //متد SaveChanges تعداد سطرهایی که در تیبل تغییر کردن رو برمیگردونه
        }
        
        public async Task<T> UpdateAsync(T YourEntity)
        {
             _context.Set<T>().Update(YourEntity);  
            await _context.SaveChangesAsync();

            //try { } 
            //catch { throw new ArgumentException("ولت ذخیره نشد"); }

            return YourEntity; 
        }

        public async Task RemoveAsync(T YourEntity)
        {
             _context.Set<T>().Remove(YourEntity);

            //try { } 
            //catch { throw new ArgumentException("ولت ذخیره نشد"); }
            
             await _context.SaveChangesAsync(); 
        }



    }
}
