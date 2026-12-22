using Application.Commands;
using Domain.Entities;
using Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Commands
{
    public class AddWalletHandler     
    {
        private readonly IGenericRepository<Wallet> _iGenericRepository;

        public AddWalletHandler(IGenericRepository<Wallet> iGenericRepository)
        {
            _iGenericRepository = iGenericRepository;
        }


        public async Task<bool> HandleAsync(AddWalletCommand command)
        {
            var newWallet = new Wallet {
                Id = Guid.NewGuid(),
                UserId = command.UserId,
                Balance = command.InitialBalance
            };
            
            return await _iGenericRepository.AddAsync(newWallet);//?
        }
    }
}

