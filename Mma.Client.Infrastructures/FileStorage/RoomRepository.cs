using Mma.Client.Domains.entities;
using Serilog;

namespace Mma.Client.Infrastructures.FileStorage;

/// <summary>
/// This class is responsible for reading and writing <see cref="Room"/> objects to and from a CSV file.
/// </summary>
public class RoomRepository : CsvRepository<Room>
{
    private static readonly ILogger Logger = Log.ForContext<RoomRepository>();

    /// <summary>
    /// Initializes a new instance of the <see cref="RoomRepository"/> class.
    /// </summary>
    /// Constructor
    /// <param name="filePath">The rooms csv file path.</param>
    public RoomRepository(string filePath) : base(filePath)
    {
    }

    public override Room? GetById(string id)
    {
        return GetAll().FirstOrDefault(r => r.IdRoom == id);
    }

    public override Room ParseLine(string line)
    {
        string[] values = line.Split(',');
        if (values.Length != 3)
        {
            Logger.Information("Le nombre de colonne n'est pas correct");
            throw new IndexOutOfRangeException("Le nombre de colonne n'est pas correct");
        }

        var room = new Room(values[0], values[1], int.Parse(values[2]));
        return room;
    }
}
