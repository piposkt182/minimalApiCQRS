using Application.Abstractions;
using Domain.Models;

namespace Application.Cities.Commands
{
    public record UpdateCityCommand(int Id, string Name) : ICommand<City>
    {
    }
}
