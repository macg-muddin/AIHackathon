using System.Threading.Tasks;

namespace UserManagement.Application.Abstractions
{
    public interface IEmailService
    {
        Task SendWelcomeEmailAsync(string email, string displayName);
    }
}
