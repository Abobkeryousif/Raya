namespace Raya.Infrastructure.Implemention
{
    public class Unitofwork : IUnitofwork
    {
        public Unitofwork(ApplicationDbContaxt contaxt)
        {
            UserRepository = new UserRepository(contaxt);
        }
        public IUserRepository UserRepository {  get; }
    }
}
