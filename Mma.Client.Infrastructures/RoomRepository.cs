using Mma.Client.Domains.entities;

namespace Mma.Client.Infrastructures;
using Serilog;

public class RoomRepository : CsvRepository<Room>
{
    private static readonly ILogger Logger = Log.ForContext<RoomRepository>();

    public RoomRepository(string filePath) : base(filePath)
    {
    }

    protected override Room ParseLine(string line)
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
