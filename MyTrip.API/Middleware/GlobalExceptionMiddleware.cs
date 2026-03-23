namespace MyTrip.API.Middleware;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using System.Net;
using FluentValidation;

public class GlobalExceptionMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<GlobalExceptionMiddleware> _logger;

        public GlobalExceptionMiddleware(
            RequestDelegate next,
            ILogger<GlobalExceptionMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }

        catch (MyTrip.Domain.Exceptions.DomainException ex)
        {
            context.Response.StatusCode = StatusCodes.Status403Forbidden;

            await context.Response.WriteAsJsonAsync(new
            {
                title = "Operación no permitida",
                status = 403,
                detail = ex.Message,
                instance = context.Request.Path
            });
        }
        catch (Exception ex)
        {
            context.Response.StatusCode = StatusCodes.Status500InternalServerError;

            await context.Response.WriteAsJsonAsync(new
            {
                title = "Error inesperado",
                status = 500,
                detail = "Ocurrió un error inesperado. Intente más tarde.",
                instance = context.Request.Path
            });
        }
    }
    

        private Task HandleExceptionAsync(HttpContext context, Exception ex)
        {
            _logger.LogError(ex, "Unhandled exception occurred");

            var problem = new ProblemDetails();
            problem.Instance = context.Request.Path;

            switch (ex)
            {
                // Regla de negocio violada
                case InvalidOperationException:
                    problem.Status = (int)HttpStatusCode.UnprocessableEntity;
                    problem.Title = "Regla de negocio inválida";
                    problem.Detail = ex.Message;
                    break;

                // Recurso no encontrado
                case KeyNotFoundException:
                    problem.Status = (int)HttpStatusCode.NotFound;
                    problem.Title = "Recurso no encontrado";
                    problem.Detail = ex.Message;
                    break;

                // Validaciones (si usas FluentValidation)
                case FluentValidation.ValidationException validationException:
                    problem.Status = (int)HttpStatusCode.BadRequest;
                    problem.Title = "Errores de validación";
                    problem.Extensions["errors"] = validationException.Errors
                        .GroupBy(e => e.PropertyName)
                        .ToDictionary(
                            g => g.Key,
                            g => g.Select(e => e.ErrorMessage).ToArray()
                        );
                    break;

                // Error inesperado
                default:
                    problem.Status = (int)HttpStatusCode.InternalServerError;
                    problem.Title = "Error inesperado";
                    problem.Detail = "Ocurrió un error inesperado. Intente más tarde.";
                    break;
            }

            context.Response.ContentType = "application/problem+json";
            context.Response.StatusCode = problem.Status.Value;

            var options = new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            };

            return context.Response.WriteAsync(
                JsonSerializer.Serialize(problem, options));
        }
    }

