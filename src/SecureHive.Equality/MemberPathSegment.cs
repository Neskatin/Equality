namespace SecureHive.Equality;

public sealed class MemberPathSegment(string text)
{
    public string Text { get; } = text;

    public static MemberPathSegment Property(string name) => new(name);

    public static MemberPathSegment Field(string name) => new(name);

    public static MemberPathSegment Index(int index) => new($"[{index}]");

    public static MemberPathSegment Key(object? key) => new($"[{key}]");

    public static MemberPathSegment Added() => new("[+]");

    public static MemberPathSegment Removed() => new("[-]");

    public override string ToString() => Text;
}
