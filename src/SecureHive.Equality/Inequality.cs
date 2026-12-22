namespace SecureHive.Equality;

public sealed class Inequality(MemberPath path, object? left, object? right)
{
    public MemberPath Path { get; } = path;

    public object? Left { get; } = left;

    public object? Right { get; } = right;

    public override string ToString() => $"{Path}: {Left} -> {Right}";
}
