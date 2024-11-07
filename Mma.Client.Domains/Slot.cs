namespace Mma.Client.Domains;

public record Slot(TimeOnly Start, TimeOnly End)
{
    public bool IsOverlapping(Slot other)
    {
        return Start < other.End && other.Start < End;
    }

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

    public override int GetHashCode() => HashCode.Combine(Start, End);
    public override string ToString() => $"{Start}:{End}";
}
