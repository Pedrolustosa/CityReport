namespace CityReport.Application.Interfaces.Identity;

public interface ILoginAttemptLimiter
{
    void Acquire(string ipAddress, string email);

    void Reset(string ipAddress, string email);
}
