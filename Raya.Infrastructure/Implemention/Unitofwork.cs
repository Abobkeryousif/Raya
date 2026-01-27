using Microsoft.AspNetCore.Http;

namespace Raya.Infrastructure.Implemention
{
    public class Unitofwork : IUnitofwork
    {
        public Unitofwork(ApplicationDbContaxt contaxt,IConfiguration configuration,IHttpContextAccessor httpContext,ITokenServices tokenServices)
        {
            UserRepository = new UserRepository(contaxt,tokenServices);
            TokenServices = new TokenServices(configuration,httpContext);
        }
        public IUserRepository UserRepository {  get; }

        public ITokenServices TokenServices {  get; }
    }
}
