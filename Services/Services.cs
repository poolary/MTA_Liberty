using Mta_Project.Database;

namespace Mta_Project.Services
{
    public class ServicesToApiHttp
    {
        private readonly AppDbContext _appDbContext;

        public ServicesToApiHttp(AppDbContext appDbContext)
        {
            _appDbContext = appDbContext;
        }

    }


}
