using System;

namespace ApplicationLogSystem.Queries.Users.GetUserTIme
{
    public class GetUserCreationStatisticsQuery
    {
        public DateTime StartDate { get; set; } = DateTime.MinValue;
        public DateTime EndDate { get; set; } = DateTime.MaxValue;
    }
}
