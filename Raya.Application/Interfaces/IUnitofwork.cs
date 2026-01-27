namespace Raya.Application.Interfaces
{
    public interface IUnitofwork
    {
        public IUserRepository UserRepository { get; }
        public ITokenServices TokenServices { get; }
    }
}
