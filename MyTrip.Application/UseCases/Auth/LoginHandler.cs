using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MyTrip.Application.Common.Interfaces;
using MyTrip.Application.Interfaces.Repositories;
using MyTrip.Domain.Enums;

namespace MyTrip.Application.UseCases.Auth
{
    public class LoginHandler
    {
        private readonly IUserRepository _repository;
        private readonly IPasswordHasher _hasher;
        private readonly IJwtProvider _jwtProvider;
        private readonly IDriverRepository _driverRepository;

        public LoginHandler(
            IUserRepository repository,
            IPasswordHasher hasher,
            IJwtProvider jwtProvider,
            IDriverRepository driverRepository)

        {
            _repository = repository;
            _hasher = hasher;
            _jwtProvider = jwtProvider;
            _driverRepository = driverRepository;
        }

        public async Task<string> HandleAsync(LoginCommand command)
        {
            var user = await _repository.GetByEmailAsync(command.Email);

            if (user is null)
                throw new UnauthorizedAccessException("Credenciales inválidas.");

            var isValid = _hasher.Verify(command.Password, user.PasswordHash);

            if (!isValid)
                throw new UnauthorizedAccessException("Credenciales inválidas.");
            
            if (user.Role == UserRole.Driver) 
            {
                var driver = await _driverRepository.GetByUserIdAsync(user.Id);
                if (driver == null)
                    throw new InvalidOperationException("El usuario conductor no tiene perfil de conductor registrado.");

                // Usar el método sobrecargado con driverId
                return _jwtProvider.GenerateToken(user, driver.Id);
            }

            return _jwtProvider.GenerateToken(user);
        }
    }
}
