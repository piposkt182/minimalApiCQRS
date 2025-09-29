
using Application.Abstractions;
using Application.Users.Queries;
using Domain.Models;
using MediatR;


namespace Application.Users.QueryHandler
{
    public class UserLoginHandler : IRequestHandler<UserLoginQuery, User>
    {
        private readonly IUserRepository _userRepository;
        public UserLoginHandler(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }
        public async Task<User> Handle(UserLoginQuery request, CancellationToken cancellationToken)
        {
             return await _userRepository.GetUserByEmail(request.email);
        }
    }
}
