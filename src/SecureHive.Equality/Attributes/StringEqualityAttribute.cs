namespace SecureHive.Equality;

[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field, Inherited = true)]
public sealed class StringEqualityAttribute(StringComparison comparisonType) : Attribute
{
    public StringComparison ComparisonType { get; } = comparisonType;
}
