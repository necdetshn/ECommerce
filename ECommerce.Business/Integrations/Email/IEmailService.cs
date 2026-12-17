using System;
using System.Collections.Generic;
using System.Text;

namespace ECommerce.Integrations.Email;

public interface IEmailService
{
    Task SendEmailAsync(string to, string subject, string body, bool isHtml = true);

    Task SendPasswordResetEmailAsync(string toEmail, string userName, string resetLink);

    Task SendEmailConfirmationAsync(string toEmail, string userName, string confirmLink);

    Task SendWelcomeEmailAsync(string toEmail, string userName, string? shoppingUrl = null);
}