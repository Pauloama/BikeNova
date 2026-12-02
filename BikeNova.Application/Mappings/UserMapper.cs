using BikeNova.Application.DTOs;
using BikeNova.Domain.Models;
using Riok.Mapperly.Abstractions;

namespace BikeNova.Application.Mappings;

public interface IUserMapper
{
    UserResponseDto ToResponseDto(User user);
    User ToEntity(UserRegisterDto dto);
    User ToEntity(UserCreateDto dto);
    void UpdateEntity(UserCreateDto dto, User target);
}

[Mapper]
public partial class UserMapper : IUserMapper
{
    [MapperIgnoreSource(nameof(User.PasswordHash))]
    [MapperIgnoreSource(nameof(User.PasswordSalt))]
    public partial UserResponseDto ToResponseDto(User user);

    [MapperIgnoreSource(nameof(UserRegisterDto.Password))]
    [MapperIgnoreTarget(nameof(User.Id))]
    [MapperIgnoreTarget(nameof(User.PasswordHash))]
    [MapperIgnoreTarget(nameof(User.PasswordSalt))]
    public partial User ToEntity(UserRegisterDto dto);

    [MapperIgnoreTarget(nameof(User.Id))]
    [MapperIgnoreTarget(nameof(User.PasswordHash))]
    [MapperIgnoreTarget(nameof(User.PasswordSalt))]
    public partial User ToEntity(UserCreateDto dto);

    public void UpdateEntity(UserCreateDto dto, User target)
    {
        target.Update(dto.Username, dto.Plan);
    }
}
