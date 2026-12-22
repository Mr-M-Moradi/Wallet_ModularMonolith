using Application.Commands;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;

namespace WalletAndTransUI.Controllers
{
    public class HomeController : Controller
    {
        private readonly AddWalletHandler _addWalletHandler;

        public HomeController(AddWalletHandler addWalletHandler)   
        {
            _addWalletHandler = addWalletHandler;
        }
        [HttpGet]
        public async Task<IActionResult> AddWallet(string UserId, decimal InitialBalance)
        {
           var command = new AddWalletCommand(UserId, InitialBalance); 
            var result = await _addWalletHandler.HandleAsync(command);
            return Ok(result.ToString());
        }

    }
}
