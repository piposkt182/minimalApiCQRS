using Application.Abstractions;
using Application.Cities.Queries;
using Domain.Models;

namespace Application.Cities.QueryHandler
{
    public class GetAllCitiesHandler : IQueryHandler<GetAllCitiesQuery, IEnumerable<City>>
    {
        private readonly IRepository<City> _repository;
        public GetAllCitiesHandler(IRepository<City> repository)
        {
            _repository = repository;
        }
        public async Task<IEnumerable<City>> HandleAsync(GetAllCitiesQuery query, CancellationToken cancellationToken)
        {
            var cities = await _repository.GetAllAsync();
            return cities;
        }
    }
}
