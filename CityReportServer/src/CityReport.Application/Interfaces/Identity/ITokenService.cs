using CityReport.Application.Auth.Dtos;

namespace CityReport.Application.Interfaces.Identity;

public interface ITokenService
{
    TokenDto CreateToken(UserDto user);
}
