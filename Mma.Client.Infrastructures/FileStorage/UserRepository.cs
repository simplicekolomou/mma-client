using Mma.Client.Domains.entities;
using Serilog;

namespace Mma.Client.Infrastructures.FileStorage;

/// <summary>
/// This class is responsible for reading and writing <see cref="User"/> objects to and from a CSV file.
/// </summary>
public class UserRepository : CsvRepository<User>
{
    private static readonly ILogger Logger = Log.ForContext<UserRepository>();

    /// <summary>
    /// Initializes a new instance of the <see cref="UserRepository"/> class.
    /// </summary>
    /// Constructor
    /// <param name="filePath"> The users csv file path.</param>
    public UserRepository(string filePath) : base(filePath)
    {
    }

    public override User ParseLine(string line)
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

    public override User? GetById(string id)
    {
        return GetAll().FirstOrDefault(u => u.Matricule == id);
    }
}
