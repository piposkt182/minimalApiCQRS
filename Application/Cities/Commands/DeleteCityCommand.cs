using Application.Abstractions;

namespace Application.Cities.Commands
{
    public record DeleteCityCommand(int id) : ICommand
    {
    }
}
