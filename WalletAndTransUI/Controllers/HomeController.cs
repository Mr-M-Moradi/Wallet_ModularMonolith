using Application.Commands;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
//using MediatR;
//به روش مدیتاتر خودمدیتاتر تزریق و ارسال رو انجام میده

namespace WalletAndTransUI.Controllers
{
    public class HomeController : Controller
    {
        //اینترفیسها در هرلایه نقش دریچه ای به اون لایه را میتونن بازی کنن و همینطور دریچه ای برای تستر...اینترفیس ریپازتوری لایه ی دامین اصلا اینجا یوز و ایجاد نمیشود بلکه در اپلیکیشن باید ایجاد شود 
        //private readonly IMediator _mediator;
        //private readonly ICommandHandler<AddWalletCommand, bool> _iCommandHandler; //ساخت نمونه اولیه از رابط/اینترفیس لایه اپلیکیشن که جنریک هم هست و پارامتراولش تایپ کامند و دومی ریترن تایپ هتسش 
        private readonly AddWalletHandler _addWalletHandler;

        public HomeController(AddWalletHandler addWalletHandler)     //ICommandHandler<AddWalletCommand, bool> iCommandHandler
        {
            _addWalletHandler = addWalletHandler;
        }

        //localhost:25067/Home/AddWallet?UserId=001&InitialBalance=11
        [HttpGet]
        public async Task<IActionResult> AddWallet(string UserId, decimal InitialBalance)
        {
           var command = new AddWalletCommand(UserId, InitialBalance); //ساخت شی از کامندولت با ورودیهای ریکوئست برای پاس دادنش به اینترفیس کامندهندلر که در AddWalletHandler پیاده سازی شده است
            var result = await _addWalletHandler.HandleAsync(command);
            return Ok(result.ToString());
        }


        //[HttpGet("{id:guid}")]//Deposit سپرده
        // public async Task<IActionResult> Deposit(Guid id, [FromBody] DepositRequest request)//?
        //{
        //    //var command = new DepositCommand(id, request.Amount, request.Currency);
        //    //var result = await _mediator.Send(command);

        //    //if (!result.IsSuccess)
        //    //    return BadRequest(result.Error);

        //    //return Ok(result.Data);
        //}


        //public async Task<IActionResult> GetWallets(Guid id)
        //{
        //    //var query = new GetWalletQuery(id);
        //    //var result = await _mediator.Send(query);

        //    return Ok(result);
        //}





    }
}
