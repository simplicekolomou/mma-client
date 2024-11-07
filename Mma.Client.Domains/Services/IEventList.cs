using Mma.Client.Domains.entities;

namespace Mma.Client.Domains.Services;

public interface IEventList : IEnumerable<Event>
{
    string Name { get; set; }

    Event this[string key] { get; }
    Event this[int pos] { get; }

    // Méthode
    void Add(Event newEvent);
    void Toggle(int eventIndex);

}
