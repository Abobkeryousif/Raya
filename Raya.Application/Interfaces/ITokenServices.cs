namespace Raya.Application.Interfaces
{
    public interface ITokenServices
    {
        string GenerateToken(User user);
        void WriteTokenAtHttpOnlyCookie(string cookieName , string token, DateTime expiretion);
    }
}
