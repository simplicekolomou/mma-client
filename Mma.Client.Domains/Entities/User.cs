namespace Mma.Client.Domains.entities;

/// <summary>
/// Represents a user with a matricule, name, and email.
/// </summary>
/// <param name="Matricule">The unique identifier for the user.</param>
/// <param name="Name">The name of the user.</param>
/// <param name="Email">The email address of the user.</param>
public record User(string Matricule, string Name, string Email){};
