namespace Mma.Client.Domains.entities;

/// <summary>
/// This record represents a user of system.
/// </summary>
/// <param name="Matricule">The user's id.</param>
/// <param name="Name">The user's name.</param>
/// <param name="Email">The user's email.</param>
public record User(string Matricule, string Name, string Email){};
