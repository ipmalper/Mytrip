using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MyTrip.Application.Common.Interfaces;
using MyTrip.Application.Interfaces.Repositories;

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

        public async Task<string> HandleAsync(LoginCommand command)
        {
            var user = await _repository.GetByEmailAsync(command.Email);

            if (user is null)
                throw new UnauthorizedAccessException("Credenciales inválidas.");

            var isValid = _hasher.Verify(command.Password, user.PasswordHash);

            if (!isValid)
                throw new UnauthorizedAccessException("Credenciales inválidas.");

            return _jwtProvider.GenerateToken(user);
        }
    }
}
