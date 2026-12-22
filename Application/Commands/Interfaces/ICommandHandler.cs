using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Commands.Interfaces
{
    public interface ICommandHandler<TCommand,TResult> where TCommand:class
    {
        Task<TResult> HandleAsync(TCommand command);
    }
}
