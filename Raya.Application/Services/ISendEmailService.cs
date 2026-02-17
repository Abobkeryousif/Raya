namespace Raya.Application.Services
{
    public interface ISendEmailService
    {
        void SendEmail(string mailTo, string subject, string message);
    }
}
