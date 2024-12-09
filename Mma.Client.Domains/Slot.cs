namespace Mma.Client.Domains;

/// <summary>
/// This record represents a time slot.
/// </summary>
/// <param name="Start">The start time.</param>
/// <param name="End">The end time.</param>
public record Slot(TimeOnly Start, TimeOnly End)
{
    /// <summary>
    /// This method checks if this time slot overlaps with another time slot.
    /// </summary>
    /// <param name="other">The slot you're comparing.</param>
    /// <returns>Returns true if the slots are overlapping, false otherwise.</returns>
    public bool IsOverlapping(Slot other)
    {
        return Start < other.End && other.Start < End;
    }

    /// <summary>
    /// This methode verifies if two time slots are equal.
    /// </summary>
    /// <param name="other">The slot you're comparing.</param>
    /// <returns>Returns true if the slots are equal, false otherwise.</returns>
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
    /// This method returns the hash code of the time slot.
    /// </summary>
    /// <returns>Returns an integer representing the object's hash code.</returns>
    public override int GetHashCode() => HashCode.Combine(Start, End);

    /// <summary>
    /// This method returns a string representation of the time slot.
    /// </summary>
    /// <returns>Returns the string slot.</returns>
    public override string ToString() => $"{Start}:{End}";
}
