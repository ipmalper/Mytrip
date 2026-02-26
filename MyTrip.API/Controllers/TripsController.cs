using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MyTrip.API.Contracts.Requests;
using MyTrip.API.Contracts.Responses;
using MyTrip.Application.Interfaces.Repositories;
using MyTrip.Application.UseCases.ConfirmPickup;
using MyTrip.Application.UseCases.ScheduleTrip;
using MyTrip.Domain.ValueObjects;
using MyTrip.API.Controllers.Base;

namespace MyTrip.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TripsController : ApiControllerBase
    {
        private readonly ScheduleTripHandler _handler;
        private readonly ConfirmPickupHandler _confirmPickupHandler;
        

        public TripsController(ScheduleTripHandler handler,
            ConfirmPickupHandler confirmPickupHandler
            )
        {
            _handler = handler;
            _confirmPickupHandler = confirmPickupHandler;
            
        }

        [HttpPost]
        public async Task<IActionResult> ScheduleTrip([FromBody] ScheduleTripRequest request)
        {
            // 🔐 Simulación de usuario autenticado (demo)
            var parentId = Guid.Parse("11111111-1111-1111-1111-111111111111");

            var address = new Address(
                request.Street,
                request.City,
                request.State,
                request.PostalCode
            );

            var command = new ScheduleTripCommand(
                parentId,
                request.ChildId,
                request.ScheduledDateTime,
                address
            );
            var result = await _handler.HandleAsync(command);

            if (result.IsError)
                return HandleFailure(result); // Usa el método de la base controller

            return Ok(new ScheduleTripResponse
            {
                TripId = result.Value,
                Message = "Trip scheduled successfully"
            });
        }

        [Authorize(Roles = "Driver")]
        [HttpPost("{id}/confirm-pickup")]
        public async Task<IActionResult> ConfirmPickup(Guid id)
        {
            var command = new ConfirmPickupCommand(id);
            var result = await _confirmPickupHandler.HandleAsync(command);

            if (result.IsError)
                return HandleFailure(result);

            return Ok(new { message = "Child pickup confirmed" });
        }

       
    }
}
