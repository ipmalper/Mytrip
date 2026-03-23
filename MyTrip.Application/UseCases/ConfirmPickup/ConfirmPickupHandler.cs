using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using MyTrip.Application.Interfaces.Repositories;
using MyTrip.Domain.Entities;
using MyTrip.Domain.Exceptions;
using Microsoft.AspNetCore.Http;
using System.Transactions;

namespace MyTrip.Application.UseCases.ConfirmPickup
{
    public class ConfirmPickupHandler
    {
        private readonly ITripRepository _tripRepository;
        private readonly IAuditLogRepository _auditRepository;
        private readonly IAuthorizationService _authorizationService;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public ConfirmPickupHandler(ITripRepository tripRepository, IAuditLogRepository auditLogRepository, IAuthorizationService authorizationService, IHttpContextAccessor httpContextAccessor)
        {
            _tripRepository = tripRepository;
            _auditRepository = auditLogRepository;
            _authorizationService = authorizationService;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task HandleAsync(ConfirmPickupCommand command)
        {
            var trip = await _tripRepository.GetByIdAsync(command.TripId);
            if (trip == null)
                throw new DomainException("Trip not found.");

            var user = _httpContextAccessor.HttpContext?.User;
            var authResult = await _authorizationService.AuthorizeAsync(
                user,
                trip,                    
                "MustOwnTrip");

            if (!authResult.Succeeded)
                throw new DomainException("No tienes permiso para confirmar este pickup.");

            trip.StartTrip();
            trip.ConfirmPickup();

            using var scope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);
              
            await _tripRepository.UpdateAsync(trip);
            await _auditRepository.AddAsync(
                new AuditLog(
                    "PickupConfirmed",
                    $"Trip {trip.Id} pickup confirmed"
                )
            );
            //throw new Exception("Simulando fallo audit");
            scope.Complete();
        }
    }
}
