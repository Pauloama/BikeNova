using BikeNova.Application.DTOs;
using BikeNova.Domain.Models;
using Riok.Mapperly.Abstractions;

namespace BikeNova.Application.Mappings;

public interface IBikeStationMapper
{
    BikeStationResponseDto ToResponseDto(BikeStation station);
    List<BikeStationResponseDto> ToResponseDtoList(List<BikeStation> stations);
    BikeStation ToEntity(BikeStationCreateDto dto);
    void UpdateEntity(BikeStationCreateDto dto, BikeStation target);
}

[Mapper]
public partial class BikeStationMapper : IBikeStationMapper
{
    public partial BikeStationResponseDto ToResponseDto(BikeStation station);

    public partial List<BikeStationResponseDto> ToResponseDtoList(List<BikeStation> stations);

    [MapperIgnoreTarget(nameof(BikeStation.Id))]
    [MapperIgnoreTarget(nameof(BikeStation.Bikes))]
    [MapperIgnoreTarget(nameof(BikeStation.Capacity))]
    [MapperIgnoreTarget(nameof(BikeStation.Vacancies))]
    public partial BikeStation ToEntity(BikeStationCreateDto dto);

    public void UpdateEntity(BikeStationCreateDto dto, BikeStation target)
    {
        target.Update(dto.Location);
    }

    [MapperIgnoreSource(nameof(Bike.BikeStation))]
    private partial BikeResponseDto MapBike(Bike bike);
}
