namespace Mma.Client.Domains.Services;

public interface ICsvRepository<T>
{
    IEnumerable<T> Load();
}
