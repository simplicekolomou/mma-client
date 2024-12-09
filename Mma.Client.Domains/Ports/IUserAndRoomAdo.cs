namespace Mma.Client.Domains.Ports;

/// <summary>
/// This interface is used to define the methods that will be used to interact with the storage.
/// </summary>
/// <typeparam name="T">The concrete type of object.</typeparam>
public interface IUserAndRoomAdo<T>
{
    /// <summary>
    /// This method is used to get all the objects of the type T.
    /// </summary>
    /// <returns>Returns the list of type T.</returns>
    IEnumerable<T> GetAll();

    /// <summary>
    /// This method is used to get the object of type T by its id.
    /// </summary>
    /// <param name="id">The id you're looking for.</param>
    /// <returns>Returns the object of type T if found, null otherwise.</returns>
    T? GetById(string id);
}
