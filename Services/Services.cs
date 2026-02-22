using MTA_BackEnd.Database;

namespace MTA_BackEnd.Services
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

