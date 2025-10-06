using Application.Abstractions;
using Application.Cities.Queries;
using Domain.Models;

namespace Application.Cities.QueryHandler
{
    public class GetCityByIdHandler : IQueryHandler<GetCityByIdQuery, City>
    {
        private readonly IRepository<City> _repository;
        public GetCityByIdHandler(IRepository<City> repository)
        {
            _repository = repository;
        }
        public async Task<City> HandleAsync(GetCityByIdQuery query, CancellationToken cancellationToken)
        {
            var city = await _repository.GetByIdAsync(query.id);
            return city;
        }
    }
}
