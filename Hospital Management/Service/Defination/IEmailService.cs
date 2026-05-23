namespace Hospital_Management.Service.Defination
{
    public interface IEmailService
    {
       public Task SendEmailAsync(string toEmail, string subject, string body);
    }
}
