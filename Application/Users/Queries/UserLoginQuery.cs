using Domain.Models;
using MediatR;

namespace Application.Users.Queries
{
    public record UserLoginQuery(string email, string password) : IRequest<User>;
   
}
