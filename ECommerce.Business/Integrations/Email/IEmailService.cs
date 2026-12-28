namespace ECommerce.Business.Integrations.Email;

public interface IEmailService
{
    Task SendAsync(
        string to,
        string subject, 
        string body, 
        CancellationToken cancellationToken = default);
}