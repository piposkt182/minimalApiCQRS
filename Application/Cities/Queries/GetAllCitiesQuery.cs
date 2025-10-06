using Application.Abstractions;
using Domain.Models;

namespace Application.Cities.Queries
{
    public class GetAllCitiesQuery : IQuery<IEnumerable<City>>
    {
    }
}
