using Application.Abstractions;
using Domain.Models;

namespace Application.Cities.Queries
{
    public record GetCityByIdQuery(int id) : IQuery<City> { }
   
}
