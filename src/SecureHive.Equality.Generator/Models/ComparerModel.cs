namespace SecureHive.Equality.Generator;

internal sealed record ComparerModel(EqualityKind Kind, string? ComparerType, string? MemberName, string? Value)
{
    public string? StringComparerExpression => Value;
}
