using Application.Abstractions;
using Application.Cities.Commands;
using Domain.Models;

namespace Application.Cities.CommandHandler
{
    public class CreateCityHandler : ICommandHandler<CreateCityCommand, City>
    {
        private readonly IRepository<City> _repository;
        public CreateCityHandler(IRepository<City> repository)
        {
            _repository = repository;
        }
        public async Task<City> HandleAsync(CreateCityCommand command, CancellationToken cancellationToken = default)
        {
            var city = new City
            {
                Name = command.Name,
            };
            await _repository.AddAsync(city);
            await _repository.SaveChangesAsync();
            return city;
        }
    }
}
