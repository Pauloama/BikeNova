using BikeNova.Application.DTOs;
using BikeNova.Domain.Models;
using Riok.Mapperly.Abstractions;

namespace BikeNova.Application.Mappings;

public interface IBikeMapper
{
    BikeResponseDto ToResponseDto(Bike bike);
    List<BikeResponseDto> ToResponseDtoList(List<Bike> bikes);
    Bike ToEntity(BikeCreateDto dto);
    void UpdateEntity(BikeCreateDto dto, Bike target);
}

[Mapper]
public partial class BikeMapper : IBikeMapper
{
    [MapperIgnoreSource(nameof(Bike.BikeStation))]
    public partial BikeResponseDto ToResponseDto(Bike bike);

    public partial List<BikeResponseDto> ToResponseDtoList(List<Bike> bikes);

    [MapperIgnoreTarget(nameof(Bike.Id))]
    [MapperIgnoreTarget(nameof(Bike.BikeStation))]
    public partial Bike ToEntity(BikeCreateDto dto);

    public void UpdateEntity(BikeCreateDto dto, Bike target)
    {
        target.Update(dto.Name, dto.Unlocked, dto.UseTime);
    }
}
