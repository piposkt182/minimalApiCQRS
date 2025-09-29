using Domain.Models;

namespace MinimalApi.Abstractions
{
    public interface ITokenProvider
    {
        string Create(User user);
    }
}
