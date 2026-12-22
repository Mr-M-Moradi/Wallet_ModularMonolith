using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Commands.Interfaces
{
    //توی این لایه لزومی به اینترفیس نیست برای همین حذفش کردم اگر برنامه با مدیاتر باشه که دیگه اصلا نیازی بهش نیست
    // این اینترفیس جنریک رابطی هست بین تمام رکوئستهای کامند از UI به کامندهندلر
    public interface ICommandHandler<TCommand,TResult> where TCommand:class
    {
        Task<TResult> HandleAsync(TCommand command);
    }
}
