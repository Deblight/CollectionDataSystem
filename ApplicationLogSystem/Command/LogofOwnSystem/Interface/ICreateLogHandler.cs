using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ApplicationLogSystem.Command.LogofOwnSystem.CreateLog;

namespace ApplicationLogSystem.Command.LogofOwnSystem.Interface
{
    public interface ICreateLogHandler<TCommand, TResult>
    {
        Task<TResult> HandleAsync(TCommand command);
    }
}
