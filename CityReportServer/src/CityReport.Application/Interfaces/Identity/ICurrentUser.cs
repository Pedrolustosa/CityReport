namespace CityReport.Application.Interfaces.Identity;

public interface ICurrentUser
{
    Guid GetUserId();
}
