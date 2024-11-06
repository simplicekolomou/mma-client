using Mma.Client.Domains.entities;
using Serilog;

namespace Mma.Client.Infrastructures;

public class UserRepository : CsvRepository<User>
{
    private static readonly ILogger Logger = Log.ForContext<UserRepository>();

    public UserRepository(string filePath) : base(filePath)
    {
    }

    protected override User ParseLine(string line)
    {
        string[] values = line.Split(',');
        if (values.Length != 3)
        {
            Logger.Information("Le nombre de colonne n'est pas correct");
            throw new IndexOutOfRangeException("Le nombre de colonne n'est pas correct");
        }

        var user = new User(values[0], values[1], values[2]);
        return user;
    }
}
