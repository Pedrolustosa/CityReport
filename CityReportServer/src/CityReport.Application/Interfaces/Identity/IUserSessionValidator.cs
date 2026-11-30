namespace CityReport.Application.Interfaces.Identity;

public interface IUserSessionValidator
{
    Task<bool> IsValidAsync(Guid userId, CancellationToken cancellationToken);
}
