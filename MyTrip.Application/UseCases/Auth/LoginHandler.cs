using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MyTrip.Application.Common.Interfaces;
using MyTrip.Application.Interfaces.Repositories;
using ErrorOr;
using MyTrip.Application.Common.Errors;

namespace MyTrip.Application.UseCases.Auth
{
    public class LoginHandler
    {
        private readonly IUserRepository _repository;
        private readonly IPasswordHasher _hasher;
        private readonly IJwtProvider _jwtProvider;

        public LoginHandler(
            IUserRepository repository,
            IPasswordHasher hasher,
            IJwtProvider jwtProvider)
        {
            _repository = repository;
            _hasher = hasher;
            _jwtProvider = jwtProvider;
        }

        public async Task<ErrorOr<string>> HandleAsync(LoginCommand command)
        {
            var user = await _repository.GetByEmailAsync(command.Email);

            if (user is null)
                return Errors.Authentication.InvalidCredentials;

            var isValid = _hasher.Verify(command.Password, user.PasswordHash);

            if (!isValid)
                return Errors.Authentication.InvalidCredentials;
            
            var token = _jwtProvider.GenerateToken(user);
            return token;
        }
    }
}
