using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Commands
{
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
