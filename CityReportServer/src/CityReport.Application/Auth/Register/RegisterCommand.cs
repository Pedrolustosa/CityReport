using CityReport.Application.Auth.Dtos;
using CityReport.Application.Interfaces.Cqrs;

namespace CityReport.Application.Auth.Register;

public sealed record RegisterCommand(
    string Email,
    string Password,
    string DisplayName,
    DateOnly? DateOfBirth,
    string? PhoneNumber,
    bool AcceptTerms,
    bool AcceptPrivacyPolicy) : ICommand<RegisteredUserDto>;
