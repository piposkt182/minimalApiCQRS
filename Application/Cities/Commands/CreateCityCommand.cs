
using Application.Abstractions;
using Domain.Models;

namespace Application.Cities.Commands
{
    public class CreateCityCommand : ICommand<City>
    {
        public string Name { get; set; }
    }
}
