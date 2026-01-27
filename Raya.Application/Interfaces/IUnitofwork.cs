namespace Raya.Application.Interfaces
{
    public interface IUnitofwork
    {
        public IUserRepository UserRepository { get; }
    }
}
