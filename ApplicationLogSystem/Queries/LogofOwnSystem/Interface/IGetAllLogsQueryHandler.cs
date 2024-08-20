using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationLogSystem.Queries.LogofOwnSystem.Interface
{
  
    public interface IGetAllLogsQueryHandler<TResult>
    {
        Task<TResult> HandleAsync();
    }
}

