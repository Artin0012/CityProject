using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using WebApplication1.Entities;
using WebApplication1.Models;
using WebApplication1.Repositories;

namespace WebApplication1.Controllers;

[Route("api/cities/{cityId}/PointeOfIntreset", Name = "GetPointsOfInterest")]
[ApiController]
public class PointeOfIntresetController : ControllerBase
{
    private readonly ICityInfoRepository _cityInfoRepository;
    private readonly IMapper _mapper;

    public PointeOfIntresetController(ICityInfoRepository cityInfoRepository, IMapper mapper)
    {
        _cityInfoRepository = cityInfoRepository ??
            throw new ArgumentNullException(nameof(cityInfoRepository));

        _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
    }
    #region Get

    [HttpGet]
    public async Task<ActionResult<IEnumerable<PointsOfIntresetDto>>> GetPointeOfIntreset(int cityId)
    {
        if (!await _cityInfoRepository.CityExistsAsync(cityId))
        {
            return NotFound();
        }
        var PointOfInterestForCity = await _cityInfoRepository.GetPointsOfInterestsAsync(cityId);
        return Ok(_mapper.Map<IEnumerable<PointsOfIntresetDto>>(PointOfInterestForCity));
    }

    [HttpGet("{pointeOfInterestId}", Name = "GetPointOfInterest")]
    public async Task<ActionResult<PointsOfIntresetDto>> GetPointIntrestDto(int cityId, int pointeOfInterestId)
    {
        if (!await _cityInfoRepository.CityExistsAsync(cityId))
        {
            return NotFound();
        }

        var poinOfInterest = await _cityInfoRepository.GetPointOfInterestsAsync(cityId, pointeOfInterestId);
        if (poinOfInterest == null)
        {
            return NotFound();
        }

        return Ok(_mapper.Map<PointsOfIntresetDto>(poinOfInterest));
    }
    #endregion

    #region Post

    [HttpPost]
    public async Task<ActionResult<PointsOfIntresetDto>> CreatePointOfInterest(int cityId,
        pointOfInterestCreationDto pointOfInterest)
    {
        if (!await _cityInfoRepository.CityExistsAsync(cityId))
        {
            return NotFound();
        }

        var finalPoint = _mapper.Map<Entities.PointsOfInterest>(pointOfInterest);
        await _cityInfoRepository.AddPointOfInterestForCityAsync(cityId, finalPoint);
        await _cityInfoRepository.SaveChangesAsync();

        var createPoint = _mapper.Map<Models.PointsOfIntresetDto>(finalPoint);

        return CreatedAtRoute("GetPointOfInterest", new
        {
            cityId = cityId,
            pointeOfInterestId = createPoint.Id,
        }, createPoint);
    }

    #endregion

    #region Put

    [HttpPut("{pointeOfInterestId}")]
    public async Task<ActionResult> UpdatePointOfInterest(int cityId, int pointeOfInterestId,
        PointOfInterestForUpdateDto pointOfInterest)
    {
        if (!await _cityInfoRepository.CityExistsAsync(cityId))
        {
            return NotFound();
        }

        var point = await _cityInfoRepository.GetPointOfInterestsAsync(cityId, pointeOfInterestId);
        if (point == null)
        {
            return NotFound();
        }
        _mapper.Map(pointOfInterest, point);
        await _cityInfoRepository.SaveChangesAsync();
        return NoContent();
    }

    #endregion

    #region Delete

    [HttpDelete("{pointeOfInterestId}")]
    public async Task<ActionResult> DeletePointOfInterest(int cityId, int pointeOfInterestId)
    {
        if (!await _cityInfoRepository.CityExistsAsync(cityId))
        {
            return NotFound();
        }

        var pointOfInterestEntity = await _cityInfoRepository.GetPointOfInterestsAsync(cityId, pointeOfInterestId);

        if (pointOfInterestEntity == null)
        {
            return NotFound();
        }
        _cityInfoRepository.DeletePointOfInterest(pointOfInterestEntity);
        await _cityInfoRepository.SaveChangesAsync();

        return NoContent();
    }

    #endregion
}