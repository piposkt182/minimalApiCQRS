using Application.Abstractions;
using Application.Cities.Commands;
using Domain.Models;
using MediatR;

namespace Application.Cities.CommandHandler
{
    public class DeleteCityHandler : ICommandHandler<DeleteCityCommand>
    {
        private readonly IRepository<City> _repository;
        public DeleteCityHandler(IRepository<City> repository)
        {
            _repository = repository;
        }

        public async Task HandleAsync(DeleteCityCommand command, CancellationToken cancellationToken = default)
        {
            var city = await _repository.GetByIdAsync(command.id);
            if (city == null) throw new KeyNotFoundException($"City not found {command.id}");

            _repository.Delete(city);
            await _repository.SaveChangesAsync();
        }
    }
}
