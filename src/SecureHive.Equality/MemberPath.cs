namespace SecureHive.Equality;

public sealed class MemberPath(IReadOnlyList<MemberPathSegment> segments)
{
    public static MemberPath Empty { get; } = new(new List<MemberPathSegment>());

    public IReadOnlyList<MemberPathSegment> Segments { get; } = segments;

    public MemberPath Append(MemberPathSegment segment)
    {
        var next = new List<MemberPathSegment>(Segments)
        {
            segment
        };
        return new(next);
    }

    public override string ToString() => string.Concat(Segments.Select(segment => segment.ToString()));
}
