namespace Mma.Client.Domains;

/// <summary>
/// Représente un créneau horaire avec une heure de début et une heure de fin.
/// </summary>
public record Slot(TimeOnly Start, TimeOnly End)
{
    /// <summary>
    /// Vérifie si ce créneau horaire chevauche un autre créneau horaire.
    /// </summary>
    /// <param name="other">L'autre créneau horaire à vérifier.</param>
    /// <returns>True si les créneaux se chevauchent, sinon false.</returns>
    public bool IsOverlapping(Slot other)
    {
        return Start < other.End && other.Start < End;
    }

    /// <summary>
    /// Vérifie si ce créneau horaire est égal à un autre créneau horaire.
    /// </summary>
    /// <param name="other">L'autre créneau horaire à comparer.</param>
    /// <returns>True si les créneaux sont égaux, sinon false.</returns>
    public virtual bool Equals(Slot? other)
    {
        if (other is null)
        {
            return false;
        }

        if (ReferenceEquals(this, other))
        {
            return true;
        }

        return Start.Equals(other.Start) && End.Equals(other.End);
    }

    /// <summary>
    /// Retourne le code de hachage pour ce créneau horaire.
    /// </summary>
    /// <returns>Le code de hachage pour ce créneau horaire.</returns>
    public override int GetHashCode() => HashCode.Combine(Start, End);

    /// <summary>
    /// Retourne une chaîne représentant ce créneau horaire.
    /// </summary>
    /// <returns>Une chaîne représentant ce créneau horaire.</returns>
    public override string ToString() => $"{Start}:{End}";
}
