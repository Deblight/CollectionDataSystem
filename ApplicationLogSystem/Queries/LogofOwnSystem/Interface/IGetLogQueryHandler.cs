using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ApplicationLogSystem.Queries.LogofOwnSystem.GetLog;


    namespace ApplicationLogSystem.Queries.LogofOwnSystem.Interface
    {
        public interface IGetLogQueryHandler<TQuery, TResult>
        {
            Task<TResult> HandleAsync(TQuery query);
        }
    }

