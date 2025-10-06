using Application.Abstractions.DispatcherCommand.Interfaces;
using Application.Abstractions.DispatcherQuery.Interfaz;
using Application.Cities.Commands;
using Application.Cities.Queries;
using Domain.Models;
using MediatR;
using MinimalApi.Abstractions;
using System.Xml.Linq;

namespace MinimalApi.EndpointDefinitions
{
    public class CityEndpointDefinition : ICityEndpointDefinition
    {
        public void RegisterCityEndpoint(WebApplication app)
        {
            var cities = app.MapGroup("/api/cities");

            cities.MapGet("/GetAllCities", GetAllCities);

            cities.MapPost("/", CreateCity);

            cities.MapGet("{id}", GetCityById);

            cities.MapDelete("/{id}", DeleteCity);

            cities.MapPut("/{id}", UpdateCity);
        }
        private async Task<IResult> GetAllCities(IQueryDispatcher dispatcher)
        {
            var query = new GetAllCitiesQuery();
            var cities = await dispatcher.DispatchAsync(query);
            return TypedResults.Ok(cities);
        }
        private async Task<IResult> CreateCity(ICommandDispatcher dispatcher, CreateCityCommand command)
        {
            var cityId = await dispatcher.SendAsync<CreateCityCommand, City>(command);
            return Results.Created($"/cities/{cityId}", cityId);
        }
        private async Task<IResult> GetCityById(IQueryDispatcher dispatcher, int id)
        {
            var query = new GetCityByIdQuery(id);
            var city = await dispatcher.DispatchAsync(query);
            return TypedResults.Ok(city);
        }
        private async Task<IResult> DeleteCity(ICommandDispatcher dispatcher, int Id)
        {
            var command = new DeleteCityCommand(Id);
            await dispatcher.SendAsync(command);
            return TypedResults.NoContent();
        }

        private async Task<IResult> UpdateCity(ICommandDispatcher dispatcher, City city, int Id)
        {
            var command = new UpdateCityCommand(Id,city.Name);
            var cityUpdated = await dispatcher.SendAsync<UpdateCityCommand,City>(command);
            return TypedResults.Ok(cityUpdated);
        }
    }
}
