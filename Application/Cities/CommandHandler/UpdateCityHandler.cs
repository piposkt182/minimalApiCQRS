using Application.Abstractions;
using Application.Cities.Commands;
using Domain.Models;

namespace Application.Cities.CommandHandler
{
    public class UpdateCityHandler : ICommandHandler<UpdateCityCommand, City>
    {
        private readonly IRepository<City> _repository;
        public UpdateCityHandler(IRepository<City> repository)
        {
            _repository = repository;
        }
        public async Task<City> HandleAsync(UpdateCityCommand command, CancellationToken cancellationToken = default)
        {
            var city = await _repository.GetByIdAsync(command.Id);
            if (city == null) throw new KeyNotFoundException($"City not found {command.Id}");

            city.Name = command.Name;
            _repository.Update(city);
            await _repository.SaveChangesAsync();
            return city;
        }
    }
}
