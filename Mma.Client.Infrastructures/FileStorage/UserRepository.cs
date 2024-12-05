using Mma.Client.Domains.entities;
using Serilog;

namespace Mma.Client.Infrastructures.FileStorage;

/// <summary>
/// Repository for managing user data stored in a CSV file.
/// </summary>
public class UserRepository : CsvRepository<User>
{
    private static readonly ILogger Logger = Log.ForContext<UserRepository>();

    /// <summary>
    /// Initializes a new instance of the <see cref="UserRepository"/> class.
    /// </summary>
    /// <param name="filePath"> The path to the CSV file.</param>
    public UserRepository(string filePath) : base(filePath)
    {
    }

    /// <summary>
    /// Parses a line from the CSV file into a <see cref="User"/> object.
    /// </summary>
    /// <param name="line">The line from the CSV file.</param>
    /// <returns>A <see cref="User"/> object.</returns>
    /// <exception cref="IndexOutOfRangeException">Thrown when the number of columns in the line is incorrect.</exception>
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
