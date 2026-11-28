using AppNetCore.Queries;

namespace AppNetCore.Queries
{
    public class DataAccess
    {
        public Users Users { get; set; }

        public DataAccess()
        {
            Users = new Users();
        }
    }
}