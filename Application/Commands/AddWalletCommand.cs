using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Commands
{

    // این کلاس میشه درگاهی برای تست برنامه، البته اگر اینترفیسی جنریک برای کامندهندلرها نداشته باشیم در اون صورت این کلاس میشه پارامتر اینترفیس
    public class AddWalletCommand
    {
        public string UserId { get; }
        public decimal InitialBalance { get; }

        public AddWalletCommand(string userId, decimal initialBalance)
        {
            UserId = userId;
            InitialBalance = initialBalance;
        }
    }
}
