using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
//using System.Threading.Tasks;
using WebApplication1.Models;
using WebApplication1.Repositories;

namespace WebApplication1.Controllers;

[ApiController]
[Route("api/cities")]
[Authorize(AuthenticationSchemes ="Bearer", Roles ="Admin")]
public class CitieController : ControllerBase
{
    private readonly ICityInfoRepository _cityInfoRepository;
    private readonly IMapper _mapper;
    public CitieController(ICityInfoRepository cityInfoRepository, IMapper mapper)
    {
        _cityInfoRepository = cityInfoRepository ??
            throw new ArgumentNullException(nameof(cityInfoRepository));

        _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<CityWithoutPointOfInterestDto>>> GetCities()
    {
        var Citis = await _cityInfoRepository.GetCitiseAsync();

        return Ok(
            _mapper.Map<IEnumerable<CityWithoutPointOfInterestDto>>(Citis)
            );

        //var Result = new List<CityWithoutPointOfInterestDto>();

        //foreach (var city in Citis)
        //{
        //    Result.Add(new CityWithoutPointOfInterestDto()
        //    {
        //        Id = city.Id,
        //        Name = city.Name,
        //        Discreption = city.Description,

        //    });
        //}

        //return Ok(Result);

        //return Ok(CitisDataStore.curent.cities);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetCity(int id, bool includePointsOfInterest = false)
    {
        var city = await _cityInfoRepository.GetCityeAsync(id, includePointsOfInterest);
        if (city == null)
        {
            return NotFound();
        }
        if (includePointsOfInterest)
        {
            return Ok(_mapper.Map<CityDto>(city));
        }
        return Ok(_mapper.Map<CityWithoutPointOfInterestDto>(city));
    }
}