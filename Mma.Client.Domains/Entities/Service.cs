namespace Mma.Client.Domains.Entities;

/// <summary>
/// This record represents a service that can be provided.
/// </summary>
/// <param name="IdService">The service's id.</param>
/// <param name="Description">The service's description.</param>
public record Service(int IdService, string Description);
