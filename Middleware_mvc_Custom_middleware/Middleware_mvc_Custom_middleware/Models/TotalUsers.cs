using System.Diagnostics.Eventing.Reader;
using System.Reflection.Metadata.Ecma335;

namespace Middleware_mvc_Custom_middleware.Models
{
    public class TotalUsers
    {
        //return total users in my application
        public long GetTotalUsers()
        {
            Random random = new Random();
            return random.Next(100, int.MaxValue);
        }
    }
}
