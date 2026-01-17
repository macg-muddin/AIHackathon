using System.Threading.Tasks;
using UserManagement.Application.Common;

namespace UserManagement.Application.Abstractions
{
    public interface IValidator<T>
    {
        Task<Result> ValidateAsync(T value);
    }
}
