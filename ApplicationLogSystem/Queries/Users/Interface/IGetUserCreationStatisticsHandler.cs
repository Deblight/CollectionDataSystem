using ApplicationLogSystem.Queries.Users.GetUserTIme;
using System.Collections.Generic;

namespace ApplicationLogSystem.Queries.Users.Interface
{
    public interface IGetUserCreationStatisticsHandler
    {
        List<UserCreationData> Handle(GetUserCreationStatisticsQuery query);
    }
}
