using Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure
{
    // چون در لایه نمایش نباید مستقیم از زیرساختها استفاده کرد برای همین ما یک سند ساختیم که اینجکشنها و زیرساخت های لایه زیرساخت
    //درونش تعریف بشوند و فقط در startup.cs صدا زده بشن
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(
            this IServiceCollection services, IConfiguration config)
        {  // اینجکت DbContext
            services.AddDbContext<WalletDbContext>(opt =>
                opt.UseSqlServer(config.GetConnectionString("Default")));  //ست کردن کانکشن استرینگ در ادامش بصورت لامبدا

            //2. اضافه کردن اینترفیس و پیادهسازی Dependency 
            services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));      //AddScoped(IWalletRepository, WalletRepository)

            return services;
        }
    }
}
