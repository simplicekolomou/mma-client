namespace Mma.Client.Domains.Ports;

public interface IUserAndRoomAdo<T>
{
    IEnumerable<T> GetAll();

    T? GetById(string id);
}
